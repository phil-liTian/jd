using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车费发票配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFeeInvoiceSet : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public Enum.InvoiceType InvoiceType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 经办人id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 商品名称（发票）
        /// </summary>
        public string Name { get; set; } = "车辆停放服务";
        /// <summary>
        /// 税率（发票）
        /// </summary>
        public double TaxRate { get; set; } = 0.03;
        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string ClassificationCode { get; set; } = "30405020202";
        /// <summary>
        /// 商品编码
        /// </summary>
        public long GoodsCode { get; set; } = 3040502020200000000;

        /// <summary>
        /// 规格名称
        /// </summary>
        public string Specs { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; } = "次";

        /// <summary>
        /// 分车场开票（默认为0，不分车场）
        /// </summary>
        public long IsParkInvoice { get; set; }
        /// <summary>
        /// 分车场配置信息
        /// </summary>
        public List<InvoiceSetSplit> invoiceSetSplitInfo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ParkFeeInvoiceSet()
        {
            InvoiceType = Enum.InvoiceType.NoSelect;
            CreateTime = DateTime.Now;

            IsParkInvoice = 0;
        }
    }

    /// <summary>
    /// 分车场开票信息
    /// </summary>
    public class InvoiceSetSplit 
    {
        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }
        /// <summary>
        /// 商品名称（发票）
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 税率（发票）
        /// </summary>
        public double TaxRate { get; set; }
        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string ClassificationCode { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public long GoodsCode { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string Specs { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; } = "次";
    }

}
