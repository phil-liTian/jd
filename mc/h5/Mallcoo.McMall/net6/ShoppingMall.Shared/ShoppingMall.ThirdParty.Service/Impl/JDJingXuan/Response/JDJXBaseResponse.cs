using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response
{
    /// <summary>
    /// 京东菁选
    /// </summary>
    public class JDJXBaseResponse
    {
        /// <summary>
        /// 返回码
        /// 200表示成功，参考
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 返回说明
        /// 如果status是错误码，则填写错误说明；否则固定“成功”
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 返回信息
        /// 返回的业务信息JSON
        /// </summary>
        public DataModel data { get; set; }

    }

    public class JDJXBaseResponse<T> {
        /// <summary>
        /// 返回码
        /// 200表示成功，参考
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 返回说明
        /// 如果status是错误码，则填写错误说明；否则固定“成功”
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 返回信息
        /// 返回的业务信息JSON
        /// </summary>
        public T data { get; set; }
    }

    public class DataModel
    {
        public string requestId { get; set; }
        public string sign { get; set; }
        public string bizResponse { get; set; }
        public string timestamp { get; set; }


    }
}
