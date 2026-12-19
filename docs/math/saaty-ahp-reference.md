<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Thomas L. Saaty AHP Mathematical Reference

This document summarizes the exact mathematical formulations implemented in `Ahp.Core` (`PairwiseMatrixSolver`, `AhpCalculator`, `GroupMatrixAggregator`, and `SensitivityAnalyzer`).

## 1. Fundamental Scale & Reciprocal Matrices

Pairwise judgments use Thomas L. Saaty's fundamental 1–9 scale defined in `SaatyConstants`:

- `SaatyConstants.MinScale = 1.0` (equal importance)
- `SaatyConstants.MaxScale = 9.0` (extreme importance)

For $n$ compared elements, a pairwise comparison matrix $A = [a_{ij}] \in \mathbb{R}_{>0}^{n \times n}$ is positive reciprocal:

$$a_{ii} = 1, \qquad a_{ji} = \frac{1}{a_{ij}} \quad \forall i, j \in \{1, \dots, n\}.$$

Only the strict upper triangle ($i < j$) needs to be supplied and persisted; diagonal and lower-triangle entries are enforced by construction in `PairwiseMatrix`.

## 2. Priority Vector Derivation (`PairwiseMatrixSolver`)

### Principal Right Eigenvector (Default)

The default prioritization method (`PrioritizationMethod.PrincipalEigenvector`) solves the Perron–Frobenius eigenproblem:

$$A w = \lambda_{\max} w, \qquad \sum_{i=1}^n w_i = 1, \quad w_i > 0.$$

`PairwiseMatrixSolver` computes $w$ via normalized power iteration starting from the uniform vector $w^{(0)}_i = \frac{1}{n}$:

$$v^{(t)} = A w^{(t-1)}, \qquad w^{(t)}_i = \frac{v^{(t)}_i}{\sum_{k=1}^n v^{(t)}_k}.$$

Iteration stops when $\max_i |w^{(t)}_i - w^{(t-1)}_i| < \text{tolerance}$ (default `1e-10`) or after `maxIterations` (default `1000`).

### Row Geometric Mean Method (RGMM)

`PrioritizationMethod.RowGeometricMean` derives weights directly in log-space for numerical stability:

$$g_i = \exp\!\left(\frac{1}{n} \sum_{j=1}^n \ln a_{ij}\right), \qquad w_i = \frac{g_i}{\sum_{k=1}^n g_k}.$$

For $n = 3$, RGMM produces the exact same normalized priority vector as the Principal Right Eigenvector.

### Idealized Weights

For any priority vector $w$, its idealized form scales the strongest element to $1.0$:

$$w^{\text{ideal}}_i = \frac{w_i}{\max_k w_k}.$$

## 3. Consistency Diagnostics

Given a matrix $A$ of order $n$ and its normalized priority vector $w$:

### Principal Eigenvalue Estimate

$$\lambda_{\max} = \frac{1}{n} \sum_{i=1}^n \frac{(Aw)_i}{w_i}.$$

### Consistency Index ($CI$)

$$CI = \begin{cases} 0 & \text{if } n \le 2, \\ \max\!\left(0, \dfrac{\lambda_{\max} - n}{n - 1}\right) & \text{if } n > 2. \end{cases}$$

### Saaty Random Index ($RI$) Table

`SaatyConstants.GetRandomIndex(int order)` provides Saaty's empirical table up to `MaxRandomIndexOrder = 15`:

| $n$ | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| **$RI$** | 0.00 | 0.00 | 0.58 | 0.90 | 1.12 | 1.24 | 1.32 | 1.41 | 1.45 | 1.49 | 1.51 | 1.48 | 1.56 | 1.57 | 1.59 |

When a matrix exceeds $n = 15$, `PairwiseMatrixSolver` uses $RI(15) = 1.59$ and sets `ExceedsRandomIndexOrder = true` on `MatrixPriorityResult` so callers can surface the extrapolation notice.

### Consistency Ratio ($CR$)

$$CR = \begin{cases} 0 & \text{if } n \le 2, \\ \dfrac{CI}{RI(n)} & \text{if } n > 2. \end{cases}$$

By default, judgments are considered consistent when $CR \le 0.10$ (`SaatyConstants.DefaultConsistencyThreshold`).

## 4. Inconsistency Advisor

For every upper-triangle judgment $(i, j)$ with $i < j$, `PairwiseMatrixSolver` compares the recorded entry $a_{ij}$ against the ratio implied by the derived priority vector:

$$\hat{a}_{ij} = \frac{w_i}{w_j}, \qquad d_{ij} = \max\!\left(\frac{a_{ij}}{\hat{a}_{ij}}, \, \frac{\hat{a}_{ij}}{a_{ij}}\right).$$

Entries with $d_{ij} > 1.0001$ are sorted descending by $d_{ij}$, and the top **5** suggestions (`InconsistencySuggestion`) are returned with both their current value and the implied consistent value $\hat{a}_{ij}$.

## 5. Hierarchical Synthesis (`AhpCalculator`)

For any criterion node $c$, its global weight is the product of its local weight and its parent's global weight (with root criteria anchored at $1.0$):

$$w_c^{\text{global}} = w_{\text{parent}(c)}^{\text{global}} \cdot w_c^{\text{local}}.$$

Let $\mathcal{L}$ be the set of leaf criteria and $p_{\ell, a}$ be alternative $a$'s local score under leaf $\ell$:

- **Distributive Mode (`SynthesisMode.Distributive`):** local scores are normalized to sum to $1$ within each leaf criterion ($\sum_a p_{\ell,a} = 1$).
- **Ideal Mode (`SynthesisMode.Ideal`):** local scores are idealized by dividing by the best alternative on each leaf ($p_{\ell,a}^{\text{ideal}} = p_{\ell,a} / \max_k p_{\ell,k}$). Ideal mode prevents **Belton & Gear (1983) rank reversal** when near-identical alternatives are added or duplicated.

The raw global score and final normalized score for alternative $a$ are:

$$R_a = \sum_{\ell \in \mathcal{L}} w_\ell^{\text{global}} \, p_{\ell,a}, \qquad S_a = \frac{R_a}{\sum_{k} R_k}.$$

Each leaf's normalized contribution to alternative $a$ is stored explicitly as $C_{\ell,a} = (w_\ell^{\text{global}} p_{\ell,a}) / \sum_k R_k$, ensuring $\sum_{\ell \in \mathcal{L}} C_{\ell,a} = S_a$.

## 6. Ratings (Absolute Measurement) Mode

In `EvaluationMode.Ratings`, alternatives are not compared pairwise against one another ($O(m^2)$ judgments). Instead, each leaf criterion defines a set of ordered intensity levels (`RatingIntensity`), whose priorities are computed once and idealized:

$$r_{\ell,q}^{\text{ideal}} = \frac{r_{\ell,q}}{\max_s r_{\ell,s}}.$$

Each alternative receives an intensity assignment under each leaf criterion (or a weighted combination across evaluators in AIJ mode). In Distributive mode, those assigned intensity scores are normalized across alternatives per leaf; in Ideal mode, the idealized intensity values enter synthesis directly.

## 7. Group Decision-Making (`GroupMatrixAggregator`)

Given $K$ evaluators with strictly positive raw weights, normalized weights are computed as:

$$\alpha_k = \frac{u_k}{\sum_{m=1}^K u_m}, \qquad \alpha_k > 0, \quad \sum_{k=1}^K \alpha_k = 1.$$

### AIJ — Aggregation of Individual Judgments

Each upper-triangle entry of the group matrix is the weighted geometric mean across evaluators:

$$a_{ij}^{\text{group}} = \exp\!\left(\sum_{k=1}^K \alpha_k \ln a_{ij}^{(k)}\right), \qquad a_{ji}^{\text{group}} = \frac{1}{a_{ij}^{\text{group}}}.$$

The weighted geometric mean uniquely preserves reciprocity, which is required before solving the aggregated matrices with `PairwiseMatrixSolver`.

### AIP — Aggregation of Individual Priorities

Each evaluator is evaluated independently first, producing priority vectors $p^{(k)}$ and criterion weights. Group priorities are then combined via either:

- **Weighted Geometric Mean:** $p_i^{\text{geo}} \propto \exp\!\left(\sum_{k=1}^K \alpha_k \ln p_i^{(k)}\right)$ (yields $0$ if any positively weighted evaluator assigns $0$).
- **Weighted Arithmetic Mean:** $p_i^{\text{arith}} \propto \sum_{k=1}^K \alpha_k p_i^{(k)}$.

The aggregated vector is normalized so that $\sum_i p_i = 1$.

### Consensus Index ($S^*$)

`GroupMatrixAggregator.ComputeConsensusIndex` implements the Goepel (2013) / Jost (2006) Shannon-entropy alpha-beta-gamma decomposition:

$$H(p) = -\sum_{i : p_i > 0} p_i \ln p_i$$

$$H_\alpha = \sum_{k=1}^K \alpha_k H\!\left(p^{(k)}\right), \qquad H_\gamma = H\!\left(\sum_{k=1}^K \alpha_k p^{(k)}\right), \qquad H_\beta = \max(0, H_\gamma - H_\alpha)$$

$$D_\beta = e^{H_\beta}, \qquad D_{\max} = \exp\!\left(-\sum_{k=1}^K \alpha_k \ln \alpha_k\right)$$

$$S^* = \mathrm{clamp}\!\left(1 - \frac{D_\beta - 1}{D_{\max} - 1}, \, 0, \, 1\right).$$

$S^* = 1$ denotes complete agreement across evaluators; $S^* = 0$ denotes maximal disagreement. For a single evaluator or a single alternative, $S^* = 1$.

## 8. Analytical One-Way Sensitivity Analysis (`SensitivityAnalyzer`)

When varying the local weight $t \in [0, 1]$ of any target criterion $c$ (top-level or nested) with siblings $\mathcal{S}$ under a parent of global weight $W_P$:

- The target receives new global weight $W_P \cdot t$.
- Each sibling $s \in \mathcal{S}$ is rebalanced proportionally to its baseline local weight:
  $$w_s^{\text{new}} = (1 - t) \cdot \frac{w_s^{\text{base}}}{\sum_{q \in \mathcal{S}} w_q^{\text{base}}}.$$
- Every descendant leaf under the target or a sibling scales proportionally with its branch root's global weight change.

Because every leaf weight is an affine function of $t$, the unnormalized score of each alternative $a$ is **exact and linear** in $t$:

$$s_a(t) = (1 - t)\, s_a(0) + t\, s_a(1).$$

### Exact Rank-Reversal Crossovers

Two alternatives $i$ and $j$ switch rank at the exact analytical root $t^*$ where $s_i(t^*) = s_j(t^*)$:

$$t^* = \frac{s_j(0) - s_i(0)}{\bigl(s_i(1) - s_i(0)\bigr) - \bigl(s_j(1) - s_j(0)\bigr)}.$$

Valid crossovers satisfying $\varepsilon < t^* < 1 - \varepsilon$ ($\varepsilon = 10^{-9}$) are reported together with the shared normalized score at $t^*$, sorted ascending by criterion weight. Sampled curve points normalize $s_a(t)$ by $\sum_k s_k(t)$ at every step $t \in [0, 1]$.
