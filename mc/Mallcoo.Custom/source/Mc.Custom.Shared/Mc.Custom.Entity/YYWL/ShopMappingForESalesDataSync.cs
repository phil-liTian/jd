using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YYWL
{
    /// <summary>
    /// 电商销售数据同步-商户映射配置
    /// </summary>
    public class ShopMappingForESalesDataSync : LBaseMPEntity
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户外部ID
        /// </summary>
        public string StoreCode { get; set; }

        /// <summary>
        /// 收款机号
        /// </summary>
        public string TillId { get; set; }

        /// <summary>
        /// 收款员
        /// </summary>
        public string Cashier { get; set; }

        /// <summary>
        /// 货号
        /// </summary>
        public string ItemCode { get; set; }

        /// <summary>
        /// 货品所属机构的识别码
        /// </summary>
        public string ItemOrgId { get; set; }

        /// <summary>
        /// 付款方式编号
        /// </summary>
        public string TenderCode { get; set; }

        /// <summary>
        /// 本地货币编号
        /// </summary>
        public string BaseCurrencyCode { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;
    }
}
