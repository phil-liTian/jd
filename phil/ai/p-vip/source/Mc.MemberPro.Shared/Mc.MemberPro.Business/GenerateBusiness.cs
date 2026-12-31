using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Business
{
    /// <summary>
    /// 生成类
    /// </summary>
    public static class GenerateBusiness
    {
        private static readonly DateTime _beginTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static string _processId;

        public static string ProcessId => _processId;

        static GenerateBusiness()
        {
            _processId = GetProcessId();
        }

        /// <summary>
        /// 获取进程Id
        /// </summary>
        /// <returns></returns>
        private static string GetProcessId()
        {
            int id = Process.GetCurrentProcess().Id;
            id = id & 0xFFFF;
            return id.ToString("x").PadLeft(4, '0');
        }

        /// <summary>
        /// 获取当前秒数
        /// </summary>
        /// <returns></returns>
        public static long GetNowTimestamp()
        {
            return (long)(DateTime.UtcNow - _beginTime).TotalSeconds;
        }
    }
}
