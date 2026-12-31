using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI.V1.Return
{
    /// <summary>
    /// 执行退货退积分
    /// </summary>
    public class ReturnExecuteParam
    {
        /// <summary>
        /// 消费时间（格式：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnTradeID { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }

    }
}