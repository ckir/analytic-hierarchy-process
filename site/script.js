// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

// Copy buttons for #install commands with accessible live-region feedback.
(function () {
  var statusTimers = [];
  var status = document.getElementById('copy-status');

  function say(text) {
    if (!status) { return; }
    statusTimers.forEach(clearTimeout);
    status.textContent = '';
    statusTimers = [
      setTimeout(function () { status.textContent = text; }, 50),
      setTimeout(function () { status.textContent = ''; }, 1600)
    ];
  }

  document.querySelectorAll('#install button[data-copy]').forEach(function (btn) {
    var defaultLabel = btn.textContent;
    var cmd = btn.getAttribute('data-copy');
    var what = (btn.getAttribute('aria-label') || '').replace(/^Copy command:\s*/, '');

    btn.addEventListener('click', function () {
      function done() {
        btn.textContent = 'Copied';
        say('Copied: ' + what);
        setTimeout(function () { btn.textContent = defaultLabel; }, 1500);
      }

      function selectFallback() {
        var code = btn.parentElement.querySelector('code');
        if (!code) { return; }
        say('Selected for copying: press Ctrl+C. ' + what);
        var range = document.createRange();
        range.selectNodeContents(code);
        var sel = window.getSelection();
        sel.removeAllRanges();
        sel.addRange(range);
      }

      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(cmd).then(done, selectFallback);
      } else {
        selectFallback();
      }
    });
  });
})();

// Live 3x3 Saaty Principal Right Eigenvector & Consistency Ratio demo.
(function () {
  var s01 = document.getElementById('pair-01');
  var s02 = document.getElementById('pair-02');
  var s12 = document.getElementById('pair-12');
  if (!s01 || !s02 || !s12) { return; }

  var sliders = [s01, s02, s12];
  var labels = [
    document.getElementById('val-01'),
    document.getElementById('val-02'),
    document.getElementById('val-12')
  ];
  var pairs = [[0, 1], [0, 2], [1, 2]];
  var names = ['Cost', 'Performance', 'Reliability'];
  var RI_3 = 0.58;
  var defaults = [-2, 1, 4];

  // Slider step -8..+8 maps to Saaty ratio: negative favors left, positive favors right.
  function stepToRatio(step) {
    if (step === 0) { return 1; }
    if (step < 0) { return Math.abs(step) + 1; }
    return 1 / (step + 1);
  }

  function ratioToStep(ratio) {
    var bestStep = 0;
    var bestDist = Infinity;
    for (var s = -8; s <= 8; s++) {
      var dist = Math.abs(Math.log(ratio) - Math.log(stepToRatio(s)));
      if (dist < bestDist) {
        bestDist = dist;
        bestStep = s;
      }
    }
    return bestStep;
  }

  function formatStep(step, left, right) {
    if (step === 0) { return '1 : 1 Equal'; }
    if (step < 0) { return (Math.abs(step) + 1) + ' : 1 ' + left; }
    return '1 : ' + (step + 1) + ' ' + right;
  }

  function solveEigenvector(m) {
    var n = 3;
    var w = [1 / n, 1 / n, 1 / n];
    var next = [0, 0, 0];

    for (var iter = 0; iter < 120; iter++) {
      var sum = 0;
      for (var i = 0; i < n; i++) {
        var row = 0;
        for (var j = 0; j < n; j++) {
          row += m[i][j] * w[j];
        }
        next[i] = row;
        sum += row;
      }
      var maxDiff = 0;
      for (var k = 0; k < n; k++) {
        var v = next[k] / sum;
        maxDiff = Math.max(maxDiff, Math.abs(v - w[k]));
        w[k] = v;
      }
      if (maxDiff < 1e-12) { break; }
    }

    var lambdaMax = 0;
    for (var r = 0; r < n; r++) {
      var aw = 0;
      for (var c = 0; c < n; c++) {
        aw += m[r][c] * w[c];
      }
      lambdaMax += aw / w[r];
    }
    lambdaMax /= n;

    var ci = Math.max(0, (lambdaMax - n) / (n - 1));
    var cr = ci / RI_3;
    return { weights: w, lambdaMax: lambdaMax, ci: ci, cr: cr };
  }

  function update() {
    var steps = sliders.map(function (el) { return parseInt(el.value, 10); });
    var a01 = stepToRatio(steps[0]);
    var a02 = stepToRatio(steps[1]);
    var a12 = stepToRatio(steps[2]);

    labels[0].textContent = formatStep(steps[0], names[0], names[1]);
    labels[1].textContent = formatStep(steps[1], names[0], names[2]);
    labels[2].textContent = formatStep(steps[2], names[1], names[2]);

    var m = [
      [1, a01, a02],
      [1 / a01, 1, a12],
      [1 / a02, 1 / a12, 1]
    ];

    var res = solveEigenvector(m);
    var leadIdx = 0;
    for (var i = 1; i < 3; i++) {
      if (res.weights[i] > res.weights[leadIdx]) { leadIdx = i; }
    }

    for (var k = 0; k < 3; k++) {
      var pct = (res.weights[k] * 100);
      var bar = document.getElementById('bar-' + k);
      var pctEl = document.getElementById('pct-' + k);
      if (bar) {
        bar.style.width = pct.toFixed(1) + '%';
        bar.classList.toggle('lead', k === leadIdx);
      }
      if (pctEl) {
        pctEl.textContent = pct.toFixed(1) + '%';
      }
    }

    document.getElementById('metric-lambda').textContent = res.lambdaMax.toFixed(3);
    document.getElementById('metric-ci').textContent = res.ci.toFixed(3);
    document.getElementById('metric-cr').textContent = res.cr.toFixed(3);

    var badge = document.getElementById('cr-badge');
    var fixBtn = document.getElementById('autofix-btn');
    if (res.cr <= 0.10) {
      badge.className = 'cr-badge ok';
      badge.textContent = 'Consistent \u2264 0.10';
      fixBtn.disabled = true;
    } else {
      badge.className = 'cr-badge warn';
      badge.textContent = 'Inconsistent > 0.10';
      fixBtn.disabled = false;
    }

    return { matrix: m, weights: res.weights, cr: res.cr };
  }

  sliders.forEach(function (el) {
    el.addEventListener('input', update);
  });

  document.getElementById('autofix-btn').addEventListener('click', function () {
    var state = update();
    if (state.cr <= 0.10) { return; }

    var worstIdx = 0;
    var worstDev = -1;
    for (var p = 0; p < pairs.length; p++) {
      var i = pairs[p][0];
      var j = pairs[p][1];
      var dev = Math.abs(Math.log(state.matrix[i][j]) - Math.log(state.weights[i] / state.weights[j]));
      if (dev > worstDev) {
        worstDev = dev;
        worstIdx = p;
      }
    }

    var wi = pairs[worstIdx][0];
    var wj = pairs[worstIdx][1];
    sliders[worstIdx].value = String(ratioToStep(state.weights[wi] / state.weights[wj]));
    update();
  });

  document.getElementById('reset-btn').addEventListener('click', function () {
    for (var i = 0; i < sliders.length; i++) {
      sliders[i].value = String(defaults[i]);
    }
    update();
  });

  update();
})();
