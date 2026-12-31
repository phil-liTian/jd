using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostConsole
{
    /// <summary>
    /// API参数
    /// </summary>
    public class APIParameters
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }
    }

    /// <summary>
    /// API参数
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class APIParameters<T> : APIParameters
    {
        /// <summary>
        /// 传入数据
        /// </summary>
        public T Data { get; set; }
    }
}
