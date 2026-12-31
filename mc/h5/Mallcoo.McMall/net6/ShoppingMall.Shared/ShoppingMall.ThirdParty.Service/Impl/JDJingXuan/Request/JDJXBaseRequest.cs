using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{
    /// <summary>
    /// 京东菁选
    /// </summary>
    public class JDJXBaseRequest
    {

        /// <summary>
        /// 项目ID
        /// 请求体内字段,data{project:xxx}.固定.
        /// </summary>
        public string projectId { get; set; }

        //public T data { get; set; }

        /// <summary>
        /// 第三方用户ID
        /// 请求体内字段,data{userId:xxx}.
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 京东PIN
        /// 下单接口必传，其他接口如有则传
        /// </summary>
        //public string jdPin { get; set; }
        public string orgNo { get; set; }
        public string secOrgNo { get; set; }
        public string systemId { get; set; } = "";
        public string version { get; set; } = "1.0.0";
        public string timestamp { get; set; }
        public string requestId { get; set; }

    }
}
