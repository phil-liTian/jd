using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.CustomDeclare;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    public class CustomDeclareOrderResult
    {
        /// <summary>
        ///验核机构
        /// </summary>
        public VerifyDepartmentType VerifyDepartment { get; set; }

        /// <summary>
        /// 验核机构交易流水号
        /// </summary>
        public string VerifyDepartmentTradeId { get; set; }


        /// <summary>
        /// 渠道报关单号
        /// </summary>
        public string ChannelCustomDeclareOrderId { get; set; }

        /// <summary>
        /// 订购人和支付人身份信息校验结果
        /// </summary>
        /// 
        public CertCheckResultState CertCheckResultState { get; set; }

        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ResultCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ResultMsg { get; set; }

        /// <summary>
        ///请求信息
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 响应信息
        /// </summary>
        public string ResponseInfo { get; set; }
    }
}
