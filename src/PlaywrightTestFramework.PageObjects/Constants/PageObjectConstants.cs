// PageObjectConstants.cs - Page Object module-specific constants

namespace PlaywrightTestFramework.PageObjects.Constants;

/// <summary>
/// Constants specific to the Page Object Model module.
/// </summary>
public static class PageObjectConstants
{
    /// <summary>
    /// Default selectors for common UI patterns.
    /// </summary>
    public static class Selectors
    {
        /// <summary>
        /// Common page heading selector.
        /// </summary>
        public const string PageHeading = "h1, [data-testid='page-heading']";

        /// <summary>
        /// Common navigation menu selector.
        /// </summary>
        public const string NavMenu = "nav, [role='navigation']";

        /// <summary>
        /// Common form error message selector.
        /// </summary>
        public const string FormError = ".form-error, .field-error, [data-testid='form-error']";

        /// <summary>
        /// Common toast/notification selector.
        /// </summary>
        public const string Toast = ".toast, .notification, [role='alert']";

        /// <summary>
        /// Common modal/dialog selector.
        /// </summary>
        public const string Modal = "[role='dialog'], .modal";

        /// <summary>
        /// Common overlay/backdrop selector.
        /// </summary>
        public const string Overlay = ".overlay, .backdrop, [data-testid='overlay']";
    }

    /// <summary>
    /// Locator strategy priority order.
    /// </summary>
    public static class LocatorPriority
    {
        /// <summary>
        /// Priority 1: ARIA role-based locators.
        /// </summary>
        public const int Role = 1;

        /// <summary>
        /// Priority 2: Label-based locators.
        /// </summary>
        public const int Label = 2;

        /// <summary>
        /// Priority 3: Text-based locators.
        /// </summary>
        public const int Text = 3;

        /// <summary>
        /// Priority 4: Test ID-based locators.
        /// </summary>
        public const int TestId = 4;

        /// <summary>
        /// Priority 5: CSS selector (last resort).
        /// </summary>
        public const int Css = 5;
    }

    /// <summary>
    /// Navigation constants.
    /// </summary>
    public static class Navigation
    {
        /// <summary>
        /// Default wait until state for navigation.
        /// </summary>
        public const string DefaultWaitUntil = "domcontentloaded";

        /// <summary>
        /// Maximum URL length for logging.
        /// </summary>
        public const int MaxUrlLogLength = 200;
    }
}
