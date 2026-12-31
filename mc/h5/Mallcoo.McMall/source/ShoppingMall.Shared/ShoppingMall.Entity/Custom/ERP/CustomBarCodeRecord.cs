using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 商品码生成记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomBarCodeRecord : BaseEntity,Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// skuid
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// sku 编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 当前批次剩余数据
        /// </summary>
        public long RemainCount { get; set; }

        /// <summary>
        /// 本次生成数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 批次
        /// </summary>
        public string Batch { get; set; }

       /// <summary>
       /// 起始流水号
       /// </summary>
        public long StartNbr { get; set; }

        /// <summary>
        /// 结束流水号
        /// </summary>
        public long EndNbr { get; set; }

        /// <summary>
        /// 本次流水号区间
        /// </summary>
        public string SerialNbrRange { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string Url { get; set; }
    }
}
