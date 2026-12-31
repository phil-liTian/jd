using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TrdData
{
    /// <summary>
    /// 数衍店铺销售数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GooagooShopSaleData : LIDEntity
    {
        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 数衍平台店铺编号，平台内要求唯一性；
        /// </summary>
        public string shopEntityId { get; set; }
        /// <summary>
        /// 数衍平台店铺名称；
        /// </summary>
        public string shopEntityName { get; set; }
        /// <summary>
        /// 销售日期 yyyymmdd
        /// </summary>
        public string saleTime { get; set; }
        /// <summary>
        /// 审核金额（确认金额）；使用此字段，一定要结合上报状态进行取值。当状态为已审核时，该值才是真正经过商场确认的。
        /// </summary>
        public double confirmMoney { get; set; }
        /// <summary>
        /// 上报状态：未上报=0；已上报=1；已审核=2；退回=3；审核中=4（其中，‘审核中’为多级审核流程中的状态）
        /// </summary>
        public int reviewStatus { get; set; }
        /// <summary>
        /// 上报金额
        /// </summary>
        public double claimMoneyTotal { get; set; }
        /// <summary>
        /// 上报单数
        /// </summary>
        public int claimBillTotal { get; set; }
        /// <summary>
        /// 返回原文
        /// </summary>
        public string ResponseData { get; set; }
    }
}
