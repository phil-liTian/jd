using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.Client.Auth.Util
{
    internal class LogUtil
    {
        /// <summary>
        /// LogTxt
        /// </summary>
        /// <param name="messgae"></param>
        public static void LogTxt(string messgae)
        {
            try
            {
                var path = System.AppDomain.CurrentDomain.BaseDirectory + "log" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                File.AppendAllText(path, "\r\n" + messgae+",Time:"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            catch 
            { 
            
            }

        }
    }
}