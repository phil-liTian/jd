using System.Configuration.Install;

namespace Mc.PayCenter.Util
{
    public static class InstallerHelper
    {
        public static bool Install(string exePath)
        {
            try
            {
                ManagedInstallerClass.InstallHelper(new string[] { exePath });
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static bool Uninstall(string exePath)
        {
            try
            {
                ManagedInstallerClass.InstallHelper(new string[] { "/u", exePath });
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
