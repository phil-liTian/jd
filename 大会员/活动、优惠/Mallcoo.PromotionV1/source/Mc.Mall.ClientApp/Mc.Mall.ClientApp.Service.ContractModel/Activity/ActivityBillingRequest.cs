using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    #region 开票入参
    /// <summary>
    /// 开票业务相关入参与出差
    /// </summary>
    public class ActivityBillingRequest : RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 查询类型【0、全部】
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 每页数据【默认每页10条记录】
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 分页ID
        /// </summary>
        public long PageID { get; set; } = 0;
    }

    public class ActivityToBillingRequest : RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public List<long> OrderIDList { get; set; }

    }
    #endregion

    #region 开票返回
    /// <summary>
    /// 可以开票的列表返回
    /// </summary>
    public class ActivityBillingReponse: ResponseModel<ActivityBillingResponse> { }
    public class ActivityBillingResponse
    {
        /// <summary>
        /// 查询入参
        /// </summary>
        public long PageID { get; set; } = 0;

        public List<ActivityBillingModel> BillingList { get; set; }
    }
    /// <summary>
    /// 可以开票的列表返回
    /// </summary>
    public class ActivityBillingModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 付款类型
        /// </summary>
        public PromotionPayType PayType { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double PayBonus { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal PayAmount { get; set; }
        /// <summary>
        /// 订单状态（1、报名成功；2、退款待审核;3、开票中；）
        /// </summary>
        public int OrderStatus { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperationTime { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 是否支持开票
        /// </summary>
        public bool IsSupportBilling { get; set; } = false;
    }

    public class ActivityToBillingResponse : ResponseModel<ActivityToBillingModel>{ }
    /// <summary>
    /// 开票数据
    /// </summary>
    public class ActivityToBillingModel
    {
        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BusinessOrderNo { get; set; }
        /// <summary>
        /// 跳转URL
        /// </summary>
        public string ReturnUrl { get; set; }
    }
         

    #endregion
}
