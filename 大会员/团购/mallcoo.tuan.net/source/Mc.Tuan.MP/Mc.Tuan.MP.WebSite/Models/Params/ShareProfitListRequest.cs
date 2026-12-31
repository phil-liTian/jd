namespace Mc.Tuan.MP.WebSite.Models
{
    public class ShareProfitListRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 团购Id
        /// </summary>
        public string TuanId { get; set; }
        /// <summary>
        /// 下单开始时间
        /// </summary>
        public string BeginOrderTime { get; set; }

        /// <summary>
        /// 下单结束时间
        /// </summary>
        public string EndOrderTime { get; set; }
        /// <summary>
        /// 支付开始时间
        /// </summary>
        public string BeginPayTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public string EndPayTime { get; set; }


        /// <summary>
        /// 分账完成开始时间
        /// </summary>
        public string BeginShareSuccessTime { get; set; }
        /// <summary>
        /// 分账完成结束时间
        /// </summary>
        public string EndShareSuccessTime { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string TuanOrderId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public string ShareStatus { get; set; }
        /// <summary>
        /// 是否可提现
        /// </summary>
        public string WithdrawStatus { get; set; }

        /// <summary>
        /// 分账资金解冻状态
        /// </summary>
        public string CouponStatus { get; set; }

        /// <summary>
        /// 团购分账单号
        /// </summary>
        public string TuanShareOrderId { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        public ShareProfitListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }

    }
}
