using System;
using System.Diagnostics;

namespace WebResourceManagerStudio.Helpers
{
    public static class SponsorHelper
    {
        public const string SponsorUrl = "https://github.com/sponsors/apoorvgupta1709";
        public const string LinkedInUrl = "https://www.linkedin.com/in/apoorv-gupta-298825185/";

        public static void OpenSponsorPage()
        {
            try
            {
                Process.Start(new ProcessStartInfo(SponsorUrl) { UseShellExecute = true });
            }
            catch
            {
                // Fallback
            }
        }

        public static void OpenLinkedInPage()
        {
            try
            {
                Process.Start(new ProcessStartInfo(LinkedInUrl) { UseShellExecute = true });
            }
            catch
            {
                // Fallback
            }
        }
    }
}
