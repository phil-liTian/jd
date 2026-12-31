using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallcooOpenPlatform.Dev
{
    public class AppModel
    {
        public long MallID { get; set; }
        public string AppID { get; set; }
        /// <summary>
        /// 应用名称
        /// </summary>
        public string AppName { get; set; }
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }
        /// <summary>
        /// 是否永久有效
        /// </summary>
        public bool IsPerpetual { get; set; }
        /// <summary>
        /// 应用有效开始时间[IsPerpetual等于false时有效]
        /// </summary>
        public string BeginTime { get; set; }
        /// <summary>
        /// 应用有效结束时间[IsPerpetual等于false时有效]
        /// </summary>
        public string EndTime { get; set; }
    }
}
