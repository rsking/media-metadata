// -----------------------------------------------------------------------
// <copyright file="BackButtonBehavior.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata.Controls;

/// <summary>
/// The behavior to use for navigating between the <see cref="ListDetailsView"/> list and details views.
/// </summary>
public enum BackButtonBehavior
{
    /// <summary>
    /// Automatically determine the best approach to use.
    /// </summary>
    /// <remarks>
    /// <para>If the back button controlled by <see cref="Windows.UI.Core.SystemNavigationManager"/> is already visible, the <see cref="ListDetailsView"/> will hook into that button.</para>
    /// <para>If the new NavigationView provided by the Windows UI NuGet package is used, the <see cref="ListDetailsView"/> will enable and show that button.</para>
    /// <para>Otherwise the inline button is used.</para>
    /// </remarks>
    Automatic = 0,

    /// <summary>
    /// Use a back button built into the <see cref="ListDetailsView"/>.
    /// </summary>
    Inline = 1,

    /// <summary>
    /// Use the system back button controlled by the <see cref="Windows.UI.Core.SystemNavigationManager"/>.
    /// </summary>
    System = 2,

    /// <summary>
    /// Do not enable any back buttons. Use this if you plan to handle all navigation or have your own back button in the application.
    /// </summary>
    Manual = 3,
}