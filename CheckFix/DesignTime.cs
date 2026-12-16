using System.ComponentModel;

namespace CheckFix;

/// <summary>Prevents runtime data access while a form is instantiated by the Windows Forms Designer.</summary>
internal static class DesignTime
{
    public static bool IsActive => LicenseManager.UsageMode == LicenseUsageMode.Designtime;
}
