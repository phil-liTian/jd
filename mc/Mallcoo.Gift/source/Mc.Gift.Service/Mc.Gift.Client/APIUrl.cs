using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        ///// <summary>
        ///// 车场列表地址
        ///// </summary>
        //internal const string ParkList = "Park/List";  

        /// <summary>
        /// 礼品分类列表
        /// </summary>
        internal const string GetCategoryList = "GiftManager/GetGiftCategoryList";
        /// <summary>
        /// 礼品列表
        /// </summary>
        internal const string GetList = "GiftManager/GetGiftInfoList";
        /// <summary>
        /// 礼品详情
        /// </summary>
        internal const string Get = "GiftManager/GetGiftInfoDetail";
        /// <summary>
        /// 商场礼品兑换订单
        /// </summary>
        internal const string GetMallOrderList = "GiftManager/GetMallGiftOrderList";

        /// <summary>
        /// 运营平台积分兑礼
        /// </summary>
        internal const string ExchangeForMp = "GiftManager/DoExchangeForMp";

        /// <summary>
        /// 礼品列表V2
        /// </summary>
        internal const string GetListV2 = "GiftManager/GetGiftList";

        /// <summary>
        /// 兑换礼品
        /// </summary>
        internal const string DoExchange_Open = "GiftManager/DoExchange_Open";

        /// <summary>
        /// 根据礼品Id集合获取礼品信息
        /// </summary>
        internal const string GetGiftInfosByGiftInfoIdLst = "GiftManager/GetGiftInfosByGiftInfoIdLst";

        /// <summary>
        /// 根据订单号和UID查询订单金额
        /// </summary>
        internal const string GetGiftOrderAmountByOrderNo = "GiftManager/GetGiftOrderAmountByOrderNoAsync";

        /// <summary>
        /// 获取积分换礼的待办事项
        /// </summary>
        internal const string GetTodoItemList = "Gift/GetTodoItemList";

        /// <summary>
        /// 退款审核
        /// </summary>
        internal const string AuditRefund = "GiftManager/AuditRefund";
    }
}
