using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.CardVoucher.Service.HostWinS
{
    public static class IniFileHelper
    {
        static string root = System.Reflection.Assembly.GetExecutingAssembly().Location;
        //static string path = root.Remove(root.LastIndexOf('\\') + 1) + "config.ini";
        static string path = "D:\\appservice\\service.config\\coupon.service\\config.ini";
        /// <summary>
        /// 读取
        /// </summary>
        /// <returns></returns>
        public static string ReadFile(string section, string key)
        {
            IniFile ini = new IniFile(path);
            return ini.IniReadValue(section, key);
        }
        /// <summary>
        /// 更改
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void UpdateFile(string section, string key, string value)
        {
            IniFile ini = new IniFile(path);
            ini.IniWriteValue(section, key, value);
        }

    }
}
