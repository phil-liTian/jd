using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品拓展表 存储非核心字段 mongodb
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductExpand : Repository.IEntity.IAutoIncr<long>
    {
        public ProductExpand()
        {
            this.ServiceLabelIdList = new List<long>();
        }

        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 是否开启预设商品销量
        /// </summary>
        public bool OpenedPreSaleCount { get; set; }

        /// <summary>
        /// 预设商品销量
        /// </summary>
        public long PreSaleCount { get; set; }

        /// <summary>
        /// 起购数量
        /// </summary>
        public int StartNum { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        public decimal Tax { get; set; }

        /// <summary>
        /// 增值税税率
        /// </summary>
        public decimal VATTax { get; set; }

        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string TaxCategoryCode { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string TaxProductCode { get; set; }

        /// <summary>
        /// 是否不开票 true 表示不开票 false 表示开票
        /// </summary>
        public bool BanTax { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReson { get; set; }


        /// <summary>
        /// 商品描述是否全屏展示
        /// </summary>
        public bool IsFullScreen { get; set; }

        /// <summary>
        /// 关联第三方sku  卓悦
        /// </summary>
        public List<ThirdSku> ThirdSkuList { get; set; }

        /// <summary>
        /// 是否开启商品服务标签
        /// </summary>
        public bool OpenServiceLabel { get; set; }

        /// <summary>
        /// 关联商品服务标签ID集合
        /// </summary>
        public List<long> ServiceLabelIdList { get; set; }

        /// <summary>
        /// 第三方商品模板Id
        /// </summary>
        public string ThirdProductTemplateID { get; set; }

        /// <summary>
        /// 第三方商品类型
        /// </summary>
        public string ThirdProductType { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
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
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }

    /// <summary>
    /// 关联第三方sku
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdSku
    {
        /// <summary>
        /// sku名称
        /// </summary>
        public string SkuName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// sku 价格
        /// </summary>
        public decimal SkuPrice { get; set; }

    }
}
