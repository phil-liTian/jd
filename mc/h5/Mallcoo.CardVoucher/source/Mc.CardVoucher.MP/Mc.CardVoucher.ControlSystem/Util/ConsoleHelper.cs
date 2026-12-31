using Mallcoo.Extensions;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Util
{
    /// <summary>
    /// 控制台帮助类
    /// </summary>
    internal class ConsoleHelper
    {
        private static Logger _logger = NLogFactory.Instance;

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="obs"></param>
        internal static void Log(string msg, params object[] obs)
        {
            //本身NLog就会展示在控制台中，所以此处无需单独处理
            //Console.WriteLine(msg, obs);
            _logger.Info(msg, obs);
        }
    }
}
