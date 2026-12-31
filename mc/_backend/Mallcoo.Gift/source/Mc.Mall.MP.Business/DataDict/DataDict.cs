using Mc.Gift.Enum;
using Mc.Mall.Enum;
using Mc.Redeem.Enum;
using System.Collections.Generic;

namespace Mc.Gift.MP.Business
{
    public static class DataDict
    {
        #region 状态字典
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            {Status.Deleted,"删除"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Deleted,"删除"}
        };
        #endregion

        #region 礼品管理
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<GiftStatus, string> GiftStatusDict = new Dictionary<GiftStatus, string>()
        {
            {GiftStatus.Normal, "可兑换"},
            {GiftStatus.Freezed,"冻结中"},
            {GiftStatus.Deleted,"删除"},
            {GiftStatus.Expired,"已过期"}
        };

        /// <summary>
        /// 礼品类型
        /// </summary>
        public readonly static Dictionary<Gift.Enum.GiftType, string> GiftTypeDict = new Dictionary<Gift.Enum.GiftType, string>()
        {
            {Gift.Enum.GiftType.MallCooGift, "Mallcoo CRM礼品"},
            {Gift.Enum.GiftType.CRMGift,"第三方CRM礼品"},
            {Gift.Enum.GiftType.SyncGift,"同步库存礼品"}
        };

        public readonly static Dictionary<GiftStatus, string> GiftStatusVDict = new Dictionary<GiftStatus, string>()
        {
            {GiftStatus.Normal, "可兑换"},
            {GiftStatus.Freezed,"冻结中"},
            {GiftStatus.Deleted,"已删除"}
        };


        public readonly static Dictionary<int, string> ExportStatusDict = new Dictionary<int, string>()
        {
            {0, "准备导出"},
            {1,"正在导出"},
            {2,"导出失败"},
            {3,"导出成功"},
            {4,"已过期"}
        };

        public readonly static Dictionary<GiftPayType, string> GiftPayTypeDict = new Dictionary<GiftPayType, string>()
        {
            {GiftPayType.BonusPayment, "全积分支付"},
            {GiftPayType.MixedPayment,"混合支付"}
        };
        #endregion

        #region 兑换码
        public readonly static Dictionary<RedeemType, string> RedeemTypeDict = new Dictionary<RedeemType, string>
        {
        {RedeemType.Coupon,"券"},
        {RedeemType.Bonus,"积分"},
        {RedeemType.Game,"抽奖机会"},
        {RedeemType.Link,"跳转链接"}
        };

        public readonly static Dictionary<ExportCodeStatus, string> ExportCodeStatusDict = new Dictionary<ExportCodeStatus, string>
        {
        {ExportCodeStatus.NotGenerat,"未生成"},
        {ExportCodeStatus.NotExport,"待导出"},
        {ExportCodeStatus.Exported,"已导出"}
        };
        #endregion

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<GiftStatus, string> OperateGiftStatusDict = new Dictionary<GiftStatus, string>()
        {
            {GiftStatus.Normal, "已启用"},
            {GiftStatus.Freezed,"已冻结"},
        };
    }
}
