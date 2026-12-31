using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.YYWL
{
    public class ShopMappingForESalesDataSyncExportModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        [SubDisplayName("商户ID")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        [SubDisplayName("商户名称")]
        public string ShopName { get; set; }

        /// <summary>
        /// 商户外部ID
        /// </summary>
        [SubDisplayName("商户外部ID")]
        public string StoreCode { get; set; }

        /// <summary>
        /// 收款机号
        /// </summary>
        [SubDisplayName("收款机号")]
        public string TillId { get; set; }

        /// <summary>
        /// 收款员
        /// </summary>
        [SubDisplayName("收款员")]
        public string Cashier { get; set; }

        /// <summary>
        /// 货号
        /// </summary>
        [SubDisplayName("货号")]
        public string ItemCode { get; set; }

        /// <summary>
        /// 货品所属机构的识别码
        /// </summary>
        [SubDisplayName("货品所属机构的识别码")]
        public string ItemOrgId { get; set; }

        ///// <summary>
        ///// 付款方式编号
        ///// </summary>
        //[SubDisplayName("付款方式编号")]
        //public string TenderCode { get; set; }

        /// <summary>
        /// 本地货币编号
        /// </summary>
        [SubDisplayName("本地货币编号")]
        public string BaseCurrencyCode { get; set; }
    }
}