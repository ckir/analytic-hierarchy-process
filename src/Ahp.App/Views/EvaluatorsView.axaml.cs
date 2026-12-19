// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Avalonia.Controls;

namespace Ahp.App.Views;

/// <summary>
/// View for managing group decision-making evaluators, voting weights, AIJ/AIP aggregation,
/// consensus metrics, and offline <c>.ahp-eval.json</c> package import/export.
/// </summary>
public partial class EvaluatorsView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EvaluatorsView"/> class.
    /// </summary>
    public EvaluatorsView()
    {
        InitializeComponent();
    }
}
