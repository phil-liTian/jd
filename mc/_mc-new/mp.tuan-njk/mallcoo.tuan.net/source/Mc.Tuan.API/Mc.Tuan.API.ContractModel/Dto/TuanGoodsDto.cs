namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 团购商品传输对象
    /// </summary>
    public class TuanGoodsDto
    {
        /// <summary>
        /// 卡券规则Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 卡券名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }
        ///// <summary>
        ///// 有效开始时间
        ///// </summary>
        //public long? BeginTime { get; set; }
        ///// <summary>
        ///// 有效结束时间
        ///// </summary>
        //public long? EndTime { get; set; }
        ///// <summary>
        ///// 领取后可用天数
        ///// </summary>
        //public int? AvailableDay { get; set; }
        /// <summary>
        /// 卡券类型
        /// 1   代金券
        /// 2   折扣券
        /// 3   兑换券
        /// 4   优惠券
        /// 5   停车券
        /// 6   团购券
        /// </summary>
        public int Type { get; set; }
        ///// <summary>
        ///// 数量
        ///// </summary>
        //public int Count { get; set; }

        /// <summary>
        /// 投放Id
        /// </summary>
        public long CouponPutId { get; set; }
    }
}
