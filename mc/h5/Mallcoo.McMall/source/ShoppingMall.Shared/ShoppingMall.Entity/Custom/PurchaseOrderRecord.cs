using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 分销 订货单记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PurchaseOrderRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订货单ID
        /// </summary>
        public string PurchaseOrderNo { get; set; }

        /// <summary>
        /// 明细
        /// </summary>
        public List<PurchaseOrderRecordItem> Items { get; set; }

        /// <summary>
        /// 记录状态
        /// </summary>
        public PurchaseOrderRecordStatusEnum RecordStatus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PurchaseOrderRecord() {
            Items = new List<PurchaseOrderRecordItem>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <param name="status"></param>
        public PurchaseOrderRecord(long mallId,string orderNo,long operatorID,string operatorName, PurchaseOrderRecordStatusEnum status=PurchaseOrderRecordStatusEnum.Deducted)
        {
            Items = new List<PurchaseOrderRecordItem>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            MallID = mallId;
            PurchaseOrderNo = orderNo;
            Creator = operatorName;
            Updator = operatorName;
            CreatorID = operatorID;
            UpdatorID = operatorID;
            RecordStatus = status;
        }
    }

    /// <summary>
    /// 分销 订货单记录明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PurchaseOrderRecordItem {

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Ids(skuid)
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品规格ID
        /// </summary>
        public long ProductSpecID { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// 返还库存
        /// </summary>
        public int RecoveryStock { get; set; }
    }
}
