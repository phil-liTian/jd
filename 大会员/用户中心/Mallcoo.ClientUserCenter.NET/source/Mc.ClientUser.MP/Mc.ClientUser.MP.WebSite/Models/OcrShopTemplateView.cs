using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.ClientUser.Entity.OCRTemplate;

namespace Mc.ClientUser.MP.WebSite.Models
{
    public class OcrShopTemplateView : OcrShopTemplate
    {
        /// <summary>
        /// 是否锁定模板等级
        /// </summary>
        public bool IsLockTemplateLevel { get; set; }

        /// <summary>
        /// 是否锁定商户一级识别符
        /// </summary>
        public bool IsLockShopAlias { get; set; }

        /// <summary>
        /// 是否锁定商户二级识别符
        /// </summary>
        public bool IsLockShopAlias2 { get; set; }

        /// <summary>
        /// 是否锁定商户发票识别符
        /// </summary>
        public bool IsLockInvoiceAlias { get; set; }
        /// <summary>
        /// 是否锁定交易金额前置词
        /// </summary>
        public bool IsLockTradeAmountPrefix { get; set; }
        /// <summary>
        /// 是否锁定交易日期前置词
        /// </summary>
        public bool IsLockTradeDatePrefix { get; set; }
        /// <summary>
        /// 是否锁定交易时间前置词
        /// </summary>
        public bool IsLockTradeTimePrefix { get; set; }
        /// <summary>
        /// 是否锁定交易流水号前置词
        /// </summary>
        public bool IsLockTradeNoPrefix { get; set; }
    }
}