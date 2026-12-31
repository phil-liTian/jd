using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 新的退款订单请求参数
    /// </summary>
    public class NewRefundRequest : RefundRequest
    {
        /// <summary>
        /// 分账退回业务单号
        /// </summary>
        public string SharingReturnNo { get; set; }

        /// <summary>
        /// 需要进行分账退回数据
        /// </summary>
        public List<SharingReturn> SharingReturnData { get; set; }

        /// <summary>
        /// 补差回退数据
        /// </summary>
        public SubsidyReturnEntity SubsidyReturnEntity { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public NewRefundRequest()
        {
            SharingReturnData = new List<SharingReturn>();
            SubsidyReturnEntity = new SubsidyReturnEntity();
        }
    }

    /// <summary>
    /// 分账退回数据
    /// </summary>
    public class SharingReturn
    {

        /// <summary>
        /// 商户Id，提供更快捷的账号选择方式，这个账号的优先级比mchid的优先级高，只有当这个只传入0的时候，才会去mchid
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户商户号ID
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 回退金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 回退描述
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// 补差回退数据
    /// </summary>
    public class SubsidyReturnEntity
    {
        /// <summary>
        /// 业务补差回退订单号
        /// </summary>
        public string SubsidyReturnNo { get; set; }

        /// <summary>
        /// 补差回退金额
        /// </summary>
        public decimal SubsidyReturnAmount { get; set; }

        /// <summary>
        /// 根据比例进行退款（如果需要支付中心自己计算金额，请这个字段传入true）
        /// </summary>
        public bool ReturnAmountFromProportion { get; set; }

        /// <summary>
        /// 补差回退描述
        /// </summary>
        public string SubsidyReturnDescription { get; set; }
    }
}
