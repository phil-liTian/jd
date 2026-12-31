using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// JD商品导入任务表 - 也适用于昂捷等第三方商品导入
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDProductImportTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        
        /// <summary>
        /// 商品组ID
        /// </summary>
        public long SkuGroupCode { get; set; }

        /// <summary>
        /// 商品组名称
        /// </summary>
        public string SkuGroupName { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public List<long> ProductCategoryMapList { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 运费模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// true 默认值 JDProductList中商品不导入，商品组中其它商品全部导入
        /// flase JDProductList中商品导入，商品组中其它商品全部不导入
        /// </summary>
        public bool isAllImport { get; set; }

        /// <summary>
        /// JD商品列表
        /// 如果isAllImport为true, 则skuIDList存入所有未勾选的商品sku，商品组中其它商品全部导入
        /// 如果isAllImport为false, 则skuIDList存入所有已勾选的商品sku，商品组中其它商品全部不导入
        /// </summary>
        public List<string> skuIDList { get; set; }

        /// <summary>
        /// 应导入的sku总数量
        /// </summary>
        public long importSkuCount { get; set; }

        /// <summary>
        /// 失败的sku
        /// </summary>
        public List<FailedSku> FailedSkuList { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public ImportJDProductStatus ImportJDProductStatus { get; set; }

        /// <summary>
        /// 商品来源类型，标记商品来自哪里
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 结果说明
        /// </summary>
        public string Message { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion
        
        public JDProductImportTask()
        {
            ExcuteCount = 0;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            ImportJDProductStatus = ImportJDProductStatus.Created;
            Status = Status.Normal;
            ProductCategoryMapList = new List<long>();
            skuIDList = new List<string>();
            FailedSkuList = new List<FailedSku>();
        }
    }

    public class FailedSku
    {
        /// <summary>
        /// 失败得skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
