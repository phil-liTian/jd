using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity
{
    /// <summary>
    /// 支付宝请求返回值基类
    /// </summary>
    public class BaseAlipayMiniResponse
    {
        /// <summary>
        /// 网关返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 网关返回码描述
        /// </summary>
        public string msg { get; set; }
        /// <summary>
        /// 业务返回码，参见具体的API接口文档
        /// </summary>
        public string sub_code { get; set; }
        /// <summary>
        /// 业务返回码描述，参见具体的API接口文档
        /// </summary>
        public string sub_msg { get; set; }
        /// <summary>
        /// 签名,详见文档
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 返回执行结果是否成功
        /// </summary>
        /// <returns></returns>
        public bool IsSuccess()
        {
            return code == "10000";
        }
    }
}
