using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.JDHK
{
    /// <summary>
    /// 海库 京东pop 商品
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDPOPHKImportRecord : IEntity<string>
    {
        public JDPOPHKImportRecord()
        {
            CreateTime=DateTime.Now;
            UpdateTime=DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
            ImportStatus = ImportStatusEnum.UnImport;
        }

        public JDPOPHKImportRecord(string skuID, string warehouseCode, List<long> categortIDs, long channelID, long deliverTemplateID, long creatorID, string creator) : this()
        {
            SkuID = skuID;
            WarehouseCode = warehouseCode;
            CategortIDs = categortIDs;
            ChannelID = channelID;
            DeliverTemplateID = deliverTemplateID;
            CreatorID = creatorID;
            Creator = creator;
        }


        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 京东pop店商品ID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 仓库编码
        /// </summary>
        public string WarehouseCode { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public List<long> CategortIDs { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 导入状态 0 未导入 1 导入中 2 导入成功 10
        /// </summary>
        public ImportStatusEnum ImportStatus { get;set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 运费模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }


        /// <summary>
        /// 导入成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ImportTime { get; set; }

        /// <summary>
        /// 导出描述
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
