#!/usr/bin/env bash
# SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
# Copyright (c) 2026 Costas Kirgoussios
# Builds self-contained .deb and .rpm packages for AHP Workbench (linux-x64, linux-arm64).

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
DESKTOP_PROJECT="$REPO_ROOT/src/Ahp.Desktop/Ahp.Desktop.csproj"
PROPS_FILE="$REPO_ROOT/Directory.Build.props"
DESKTOP_ENTRY="$REPO_ROOT/installer/linux/ahp-workbench.desktop"
SPEC_FILE="$REPO_ROOT/installer/linux/ahp-workbench.spec"
ICONS_DIR="$REPO_ROOT/installer/linux/icons"

RIDS_CSV="linux-x64,linux-arm64"
FORMATS_CSV="deb,rpm"
VERSION=""
CONFIGURATION="Release"
OUTPUT_DIR="$REPO_ROOT/artifacts/packages"
SKIP_PUBLISH=0

usage() {
    cat <<'EOF'
Usage: build-linux-packages.sh [options]

Options:
  --rids <csv>           Target RIDs (default: linux-x64,linux-arm64)
  --formats <csv>        Package formats (default: deb,rpm)
  --version <semver>     Version override (defaults to <Version> in Directory.Build.props)
  --configuration <cfg>  Build configuration (default: Release)
  --output-dir <path>    Output directory (default: artifacts/packages)
  --skip-publish         Reuse existing artifacts/publish/<rid> output
  -h, --help             Show this help message
EOF
}

while [[ $# -gt 0 ]]; do
    case "$1" in
        --rids)
            RIDS_CSV="$2"
            shift 2
            ;;
        --formats)
            FORMATS_CSV="$2"
            shift 2
            ;;
        --version)
            VERSION="$2"
            shift 2
            ;;
        --configuration)
            CONFIGURATION="$2"
            shift 2
            ;;
        --output-dir)
            OUTPUT_DIR="$2"
            shift 2
            ;;
        --skip-publish)
            SKIP_PUBLISH=1
            shift
            ;;
        -h|--help)
            usage
            exit 0
            ;;
        *)
            echo "Error: unknown argument '$1'" >&2
            usage >&2
            exit 1
            ;;
    esac
done

if [[ -z "$VERSION" ]]; then
    VERSION="$(sed -n 's:.*<Version>\([^<]*\)</Version>.*:\1:p' "$PROPS_FILE" | head -n 1 | tr -d '[:space:]\r')"
    if [[ -z "$VERSION" ]]; then
        echo "Error: could not read <Version> from $PROPS_FILE" >&2
        exit 1
    fi
fi
VERSION="${VERSION#v}"
VERSION="${VERSION#V}"

if [[ ! "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+([+-].*)?$ ]]; then
    echo "Error: invalid semantic version '$VERSION'. Expected Major.Minor.Patch (with optional prerelease/build metadata)." >&2
    exit 1
fi

# Strip optional +build metadata and map prerelease '-' to '~' so versions sort properly in both Debian and RPM.
PKG_VERSION="${VERSION%%+*}"
PKG_VERSION="${PKG_VERSION//-/\~}"
PKG_RELEASE="1"

IFS=',' read -r -a RIDS <<< "$RIDS_CSV"
IFS=',' read -r -a FORMATS <<< "$FORMATS_CSV"

WANT_DEB=0
WANT_RPM=0
for fmt in "${FORMATS[@]}"; do
    case "$fmt" in
        deb) WANT_DEB=1 ;;
        rpm) WANT_RPM=1 ;;
        *)
            echo "Error: unsupported format '$fmt'. Expected 'deb' or 'rpm'." >&2
            exit 1
            ;;
    esac
done

if [[ $WANT_DEB -eq 1 ]] && ! command -v dpkg-deb >/dev/null 2>&1; then
    echo "Error: dpkg-deb not found on PATH." >&2
    exit 1
fi
if [[ $WANT_RPM -eq 1 ]] && ! command -v rpmbuild >/dev/null 2>&1; then
    echo "Error: rpmbuild not found on PATH." >&2
    exit 1
fi

mkdir -p "$OUTPUT_DIR"
OUTPUT_DIR="$(cd "$OUTPUT_DIR" && pwd)"

REQUIRED_CULTURES=(cs de el es fr it ja ko pl pt-BR ru tr zh-Hans zh-Hant)
ICON_SIZES=(16 32 48 64 128 256)
BUILT_FILES=()

WORK_ROOT="$(mktemp -d -t ahp-workbench-pkg.XXXXXX)"
trap 'rm -rf "$WORK_ROOT"' EXIT

echo "Building AHP Workbench $VERSION (package version $PKG_VERSION-$PKG_RELEASE) Linux packages..."

for rid in "${RIDS[@]}"; do
    case "$rid" in
        linux-x64)
            DEB_ARCH="amd64"
            RPM_ARCH="x86_64"
            ;;
        linux-arm64)
            DEB_ARCH="arm64"
            RPM_ARCH="aarch64"
            ;;
        *)
            echo "Error: unsupported RID '$rid'. Expected 'linux-x64' or 'linux-arm64'." >&2
            exit 1
            ;;
    esac

    publish_dir="$REPO_ROOT/artifacts/publish/$rid"
    stage_root="$WORK_ROOT/staging-$rid"

    echo ""
    echo "=== [$rid | deb=$DEB_ARCH | rpm=$RPM_ARCH] ==="

    if [[ $SKIP_PUBLISH -eq 0 ]]; then
        rm -rf "$publish_dir"
        echo "Publishing self-contained $CONFIGURATION build for $rid..."
        dotnet publish "$DESKTOP_PROJECT" \
            -c "$CONFIGURATION" \
            -r "$rid" \
            --self-contained true \
            -o "$publish_dir" \
            "-p:Version=$VERSION" \
            -p:DebugType=none \
            -p:DebugSymbols=false
    fi

    if [[ ! -f "$publish_dir/Ahp.Desktop" ]]; then
        echo "Error: expected executable not found: $publish_dir/Ahp.Desktop" >&2
        exit 1
    fi

    for culture in "${REQUIRED_CULTURES[@]}"; do
        if [[ ! -d "$publish_dir/$culture" ]]; then
            echo "Error: missing required satellite culture folder '$culture' in $publish_dir" >&2
            exit 1
        fi
    done

    # Prepare clean staging tree matching final Linux filesystem layout
    rm -rf "$stage_root"
    mkdir -p \
        "$stage_root/opt/ahp-workbench" \
        "$stage_root/usr/bin" \
        "$stage_root/usr/share/applications" \
        "$stage_root/usr/share/doc/ahp-workbench"

    cp -a "$publish_dir/." "$stage_root/opt/ahp-workbench/"
    find "$stage_root/opt/ahp-workbench" -type f -name '*.pdb' -delete
    cp "$REPO_ROOT/LICENSE" "$stage_root/opt/ahp-workbench/LICENSE"
    cp "$REPO_ROOT/THIRD-PARTY-NOTICES.md" "$stage_root/opt/ahp-workbench/THIRD-PARTY-NOTICES.md"

    # Normalize permissions (critical when staging from Windows NTFS/WSL mounts)
    find "$stage_root/opt/ahp-workbench" -type d -exec chmod 0755 {} +
    find "$stage_root/opt/ahp-workbench" -type f -exec chmod 0644 {} +
    chmod 0755 "$stage_root/opt/ahp-workbench/Ahp.Desktop"

    ln -s /opt/ahp-workbench/Ahp.Desktop "$stage_root/usr/bin/ahp-workbench"
    install -m 0644 "$DESKTOP_ENTRY" "$stage_root/usr/share/applications/ahp-workbench.desktop"
    install -m 0644 "$REPO_ROOT/LICENSE" "$stage_root/usr/share/doc/ahp-workbench/LICENSE"
    install -m 0644 "$REPO_ROOT/THIRD-PARTY-NOTICES.md" "$stage_root/usr/share/doc/ahp-workbench/THIRD-PARTY-NOTICES.md"

    for sz in "${ICON_SIZES[@]}"; do
        icon_src="$ICONS_DIR/ahp-workbench-${sz}.png"
        if [[ ! -f "$icon_src" ]]; then
            echo "Error: missing icon file $icon_src" >&2
            exit 1
        fi
        install -d -m 0755 "$stage_root/usr/share/icons/hicolor/${sz}x${sz}/apps"
        install -m 0644 "$icon_src" "$stage_root/usr/share/icons/hicolor/${sz}x${sz}/apps/ahp-workbench.png"
    done

    if [[ $WANT_DEB -eq 1 ]]; then
        deb_root="$WORK_ROOT/deb-$rid"
        deb_out="$OUTPUT_DIR/ahp-workbench_${PKG_VERSION}_${DEB_ARCH}.deb"
        rm -rf "$deb_root"
        mkdir -p "$deb_root"
        cp -a "$stage_root/." "$deb_root/"
        mkdir -p "$deb_root/DEBIAN"
        chmod 0755 "$deb_root/DEBIAN"

        installed_size="$(du -sk "$stage_root" | awk '{print $1}')"
        cat > "$deb_root/DEBIAN/control" <<EOF
Package: ahp-workbench
Version: ${PKG_VERSION}
Section: math
Priority: optional
Architecture: ${DEB_ARCH}
Installed-Size: ${installed_size}
Maintainer: Costas Kirgoussios <ckir@users.noreply.github.com>
Homepage: https://github.com/ckir/analytic-hierarchy-process
Depends: libc6, libgcc-s1, libstdc++6, libfontconfig1, libx11-6, libice6, libsm6, zlib1g
Description: Analytic Hierarchy Process (Thomas Saaty) Decision Workbench
 Cross-platform .NET 11 desktop workbench implementing Thomas L. Saaty's
 Analytic Hierarchy Process (AHP) as a full decision-analysis suite with
 multi-level hierarchies, consistency diagnostics, Ratings mode, offline
 group decision-making (AIJ/AIP), interactive sensitivity analysis, and
 multilingual report exports (PDF, JSON, CSV, Excel, Markdown, HTML)
 across 15 languages. Self-contained package bundling the .NET 11 runtime.
EOF
        chmod 0644 "$deb_root/DEBIAN/control"

        cat > "$deb_root/DEBIAN/postinst" <<'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi
exit 0
EOF
        chmod 0755 "$deb_root/DEBIAN/postinst"

        cat > "$deb_root/DEBIAN/postrm" <<'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi
exit 0
EOF
        chmod 0755 "$deb_root/DEBIAN/postrm"

        echo "Building DEB package: $deb_out"
        rm -f "$deb_out"
        dpkg-deb --root-owner-group --build "$deb_root" "$deb_out"
        BUILT_FILES+=("$(basename "$deb_out")")
    fi

    if [[ $WANT_RPM -eq 1 ]]; then
        rpm_topdir="$WORK_ROOT/rpm-$rid"
        rpm_name="ahp-workbench-${PKG_VERSION}-${PKG_RELEASE}.${RPM_ARCH}.rpm"
        rpm_out="$OUTPUT_DIR/$rpm_name"
        rm -rf "$rpm_topdir"
        mkdir -p "$rpm_topdir"/{BUILD,BUILDROOT,RPMS,SOURCES,SPECS,SRPMS}

        echo "Building RPM package: $rpm_out"
        rpmbuild -bb \
            --target "$RPM_ARCH" \
            --define "_topdir $rpm_topdir" \
            --define "_app_version $VERSION" \
            --define "_pkg_version $PKG_VERSION" \
            --define "_pkg_release $PKG_RELEASE" \
            --define "_stage_root $stage_root" \
            "$SPEC_FILE"

        produced_rpm="$rpm_topdir/RPMS/$RPM_ARCH/$rpm_name"
        if [[ ! -f "$produced_rpm" ]]; then
            echo "Error: expected RPM not found: $produced_rpm" >&2
            exit 1
        fi
        cp -f "$produced_rpm" "$rpm_out"
        BUILT_FILES+=("$rpm_name")
    fi
done

# Write SHA256SUMS.txt sorted by filename for all .deb and .rpm packages in OUTPUT_DIR
echo ""
echo "=== Linux Package Summary ==="
(
    cd "$OUTPUT_DIR"
    shopt -s nullglob
    pkg_files=(*.deb *.rpm)
    if [[ ${#pkg_files[@]} -gt 0 ]]; then
        LC_ALL=C printf '%s\n' "${pkg_files[@]}" | sort | xargs sha256sum > SHA256SUMS.txt
        ls -lh "${pkg_files[@]}"
        echo "Checksums written to: $OUTPUT_DIR/SHA256SUMS.txt"
    fi
)
