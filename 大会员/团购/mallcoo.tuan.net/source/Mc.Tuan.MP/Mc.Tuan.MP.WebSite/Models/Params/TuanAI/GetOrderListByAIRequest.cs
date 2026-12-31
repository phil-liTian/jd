namespace Mc.Tuan.MP.WebSite.Models.Params.TuanAI
{
    /// <summary>
    /// 团购订单列表
    /// </summary>
    public class GetOrderListByAIRequest
    {
        /// <summary>
        /// 商场ID--必填
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 下单开始时间 必填
        /// </summary>
       public string BeginCreateTime{get;set;}
        /// <summary>
        /// 下单结束时间 必填
        /// </summary>
        public string EndCreateTime{get;set;}
        /// <summary>
        /// 支付开始时间
        /// </summary>
        public  string BeginPayTime{get;set;}
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public  string EndPayTime{get;set;}
        /// <summary>
        /// 订单编号
        /// </summary>
        public  string Id{get;set;}
        /// <summary>
        /// 团购ID
        /// </summary>
        public  string TuanId{get;set;}
        /// <summary>
        /// 支付状态
        /// </summary>
        public  string OrderStatus{get;set;}
        /// <summary>
        /// 支付方式
        /// </summary>
        public  string PayType{get;set;}
        /// <summary>
        /// 手机号
        /// </summary>
        public  string UserMobile{get;set;}
        /// <summary>
        /// 团购类型
        /// </summary>
        public  string TuanType{get;set;}
        /// <summary>
        /// 拼单状态
        /// </summary>
        public  string GroupStatus{get;set;}
        /// <summary>
        /// 扣积分状态
        /// </summary>
        public  string ScoreStatus{get;set;}
       /// <summary>
       /// 用户ID
       /// </summary>
        public string UserId{get;set;}
        /// <summary>
        /// 发券状态
        /// </summary>
        public  string SendCouponStatus{get;set;}
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 5;
    }
}
