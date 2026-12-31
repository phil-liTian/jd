using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD
{
    /// <summary>
    /// 货号关系
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CrmShopExt : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CrmShopCode
        /// </summary>
        public string CrmShopCode { get; set; }

        /// <summary>
        /// 货号
        /// </summary>
        public string ItemCode { get; set; }

        /// <summary>
        /// 货物所属机构
        /// </summary>
        public string ItemOrgID { get; set; }

        /// <summary>
        /// 新增时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

    /// <summary>
    /// 货号关系
    /// </summary>
    public class ShopExtModel
    {
        /// <summary>
        /// 货号
        /// </summary>
        public string itemCode { get; set; }
        /// <summary>
        /// 货品所属机构编号
        /// </summary>
        public string itemOrgId { get; set; }
        public string storeCode { get; set; }
        public string tenantCode { get; set; }
    }
}
