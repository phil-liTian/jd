namespace Mc.Tuan.Service.Client
{
    /// <summary>
    /// 接口路径
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 团购列表
        /// </summary>
        internal const string GetList = "Tuan/GetList";

        /// <summary>
        /// 团购列表
        /// </summary>
        internal const string GetTuanListByMallIds = "Tuan/GetTuanListByMallIds";

        /// <summary>
        /// 团购列表
        /// </summary>
        internal const string GetShopTuanList = "Tuan/GetShopTuanList";

        /// <summary>
        /// 团购分类
        /// </summary>
        internal const string GetCategorys = "Tuan/GetCategorys";
        /// <summary>
        /// 券过期通知
        /// </summary>
        internal const string CouponExpiredNotify = "Order/CouponExpiredNotify";

        /// <summary>
        /// 团购详情
        /// </summary>
        internal const string GetTuan = "Tuan/GetTuan";

        /// <summary>
        /// 根据TuanIds获取团购列表
        /// </summary>
        internal const string GetTuanListByIds = "Tuan/GetTuanListByIds";

        #region 订单

        /// <summary>
        /// 查询订单列表
        /// </summary>
        internal const string OrderList = "Order/OrderList";

        /// <summary>
        /// 查询团购订单明细
        /// </summary>
        internal const string QueryOrderDetail = "Order/QueryOrderDetail";

        #endregion

        #region 团购退单接口

        /// <summary>
        /// 查询审核中的团购退单数量和跳转地址
        /// </summary>
        internal const string AuditingOrderCount = "Refund/AdudingOrderCount";

        #endregion

        #region 团购营销活动

        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        internal const string GetGoodsLimitChanceActivityList = "Tuan/GetGoodsLimitChanceActivityList";

        /// <summary>
        /// 添加用户购买机会
        /// </summary>
        internal const string AddUserExtraBuyChance = "Tuan/AddUserExtraBuyChance";

        /// <summary>
        /// 根据Ids获取商品限购机会活动列表
        /// </summary>
        internal const string GetTuanActivityListByIds = "Tuan/GetTuanActivityListByIds";

        #endregion
    }
}
