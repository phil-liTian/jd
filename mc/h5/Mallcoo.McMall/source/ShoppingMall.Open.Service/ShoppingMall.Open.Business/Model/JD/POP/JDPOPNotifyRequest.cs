using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD.POP
{
    /// <summary>
    /// 京东pop通知参数对象
    /// </summary>
    public class JDPOPNotifyRequest
    {
        /// <summary>
        /// 调用方应用名称
        /// </summary>
        public string appName { get; set; }
        /// <summary>
        /// json
        /// </summary>
        public string format { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public string source { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string timestamp { get; set; }
        /// <summary>
        /// 1.0.0
        /// </summary>
        public string version { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public JDPOPParam param { get; set; }

    }

    /// <summary>
    /// 通知内容
    /// </summary>
    public class JDPOPParam
    {

        public string timestamp { get; set; }
        public string skuid { get; set; }
        public int type { get; set; }
    }
}
