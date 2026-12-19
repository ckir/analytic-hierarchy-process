# SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
# Copyright (c) 2026 Costas Kirgoussios

%global debug_package %{nil}
%global _build_id_links none
%define __os_install_post %{nil}
%define __strip /bin/true

Name:           ahp-workbench
Version:        %{_pkg_version}
Release:        %{_pkg_release}
Summary:        Analytic Hierarchy Process (Thomas Saaty) Decision Workbench
License:        PolyForm-Noncommercial-1.0.0
URL:            https://github.com/ckir/analytic-hierarchy-process
ExclusiveArch:  x86_64 aarch64
AutoReqProv:    no
Requires:       libX11.so.6()(64bit), libICE.so.6()(64bit), libSM.so.6()(64bit), libfontconfig.so.1()(64bit), libstdc++.so.6()(64bit), libz.so.1()(64bit)

%description
Cross-platform .NET 11 desktop workbench implementing Thomas L. Saaty's
Analytic Hierarchy Process (AHP) as a full decision-analysis suite with
multi-level hierarchies, consistency diagnostics, Ratings mode, offline
group decision-making (AIJ/AIP), interactive sensitivity analysis, and
multilingual report exports (PDF, JSON, CSV, Excel, Markdown, HTML)
across 15 languages.

This package is self-contained and bundles the .NET 11 runtime.

%install
rm -rf %{buildroot}
mkdir -p %{buildroot}
cp -a %{_stage_root}/. %{buildroot}/

%post
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi

%postun
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi

%files
/opt/ahp-workbench
/usr/bin/ahp-workbench
/usr/share/applications/ahp-workbench.desktop
/usr/share/icons/hicolor/*/apps/ahp-workbench.png
%license /usr/share/doc/ahp-workbench/LICENSE
%doc /usr/share/doc/ahp-workbench/THIRD-PARTY-NOTICES.md
