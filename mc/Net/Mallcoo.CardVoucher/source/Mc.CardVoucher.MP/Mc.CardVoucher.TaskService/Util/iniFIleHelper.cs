using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Util
{
    public static class IniFileHelper
    {
        private static string _path = "D:\\appservice\\service.config\\Mc.CardVoucher.ExpireTask\\config.ini";

        public static void Init(string path)
        {
            _path = path;
        }

        /// <summary>
        /// 读取
        /// </summary>
        /// <returns></returns>
        public static string ReadFile(string key)
        {
            IniFile ini = new IniFile(_path);
            return ini.IniReadValue("setting", key);
        }
        /// <summary>
        /// 更改
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void UpdateFile(string key, string value)
        {
            IniFile ini = new IniFile(_path);
            ini.IniWriteValue("setting", key, value);
        }

    }
}
