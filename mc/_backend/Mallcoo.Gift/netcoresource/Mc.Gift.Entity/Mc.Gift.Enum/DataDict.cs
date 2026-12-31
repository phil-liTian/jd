using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    public static class EnumDataDict
    {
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

        public readonly static Dictionary<ExpressType, string> GiftExpressTypeDict = new Dictionary<ExpressType, string>()
        {
            {ExpressType.Express, "快递"},
            {ExpressType.SelfPickUp,"自提"}
        };

        public readonly static Dictionary<LimitStockType, string> LimitStockTypeDict = new Dictionary<LimitStockType, string>()
        {
            {LimitStockType.Everyday, "当日"},
            {LimitStockType.Weekly,"当周" },
              {LimitStockType.Monthly,"当月"}
        };
        #endregion
    }
}
