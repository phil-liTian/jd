using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取支付流水请求体
    /// </summary>
    public class UploadPayParamsResultRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付单流水号Id
        /// </summary>
        public string PayOrderFlowId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 来源
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 组件错误结果信息
        /// </summary>
        public string ComponentErrorMsg { get; set; }

        /// <summary>
        /// 组件支付状态
        /// </summary>
        public ComponentPayStatus ComponentPayStatus { get; set; }

        /// <summary>
        /// 设置Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
           return PayOrderId;
        }
    }
}
