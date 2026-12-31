//using System;

//namespace Mc.CardVoucher.TaskService.Util
//{
//    /// <summary>
//    /// 安装帮助
//    /// </summary>
//    public class Install
//    {
//        #region 安装/卸载 windows服务
//        /// <summary>
//        /// windows服务安装/卸载
//        /// </summary>
//        /// <param name="exePath"></param>
//        /// <param name="inputStr"></param>
//        /// <param name="consoleAction"></param>
//        /// <param name="winServiceAction"></param>
//        /// <param name="installMeName"></param>
//        /// <param name="uninstallMeName"></param>
//        /// <param name="consoleName"></param>
//        public static void InstallInit(string exePath, string inputStr, Action consoleAction, Action winServiceAction
//            , string installMeName = "i", string uninstallMeName = "u", string consoleName = "c")
//        {
//            Console.WriteLine("在服务器上，可 CMD 到此目录并访问 exe 文件，安装服务：{0}，卸载服务：{1}，启动控制台：{2}", installMeName, uninstallMeName, consoleName);

//            if (inputStr == installMeName)
//            {
//                //安装windows服务
//                InstallMe(exePath);
//            }
//            else if (inputStr == uninstallMeName)
//            {
//                //卸载windows服务
//                UninstallMe(exePath);
//            }
//            else if (inputStr == consoleName)
//            {
//                consoleAction();
//            }
//            else
//            {
//                winServiceAction();
//            }
//        }
//        #endregion

//        #region 安装提示

//        #endregion

//        #region Windows服务 安装/卸载
//        public static bool InstallMe(string _exePath)
//        {
//            try
//            {
//                ManagedInstallerClass.InstallHelper(new string[] { _exePath });
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("InstallMe fail：{0}", ex);
//                return false;
//            }
//            return true;
//        }
//        public static bool UninstallMe(string _exePath)
//        {
//            try
//            {
//                ManagedInstallerClass.InstallHelper(new string[] { "/u", _exePath });
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("UninstallMe fail：{0}", ex);
//                return false;
//            }
//            return true;
//        }
//        #endregion
//    }
//}
