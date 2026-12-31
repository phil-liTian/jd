using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Model
{
    public class OrderIndexModel
    {
        /// <summary>
        /// 业务来源ID
        /// 【非必填】
        /// </summary>
        public int _ops_id { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// 【非必填】
        /// </summary>
        public string _ops_data { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string redirectURL { get; set; }
    }
}