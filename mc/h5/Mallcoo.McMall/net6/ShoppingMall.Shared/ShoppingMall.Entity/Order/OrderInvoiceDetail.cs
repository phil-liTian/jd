using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单开票商品明细（提交开票请求时记录）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderInvoiceDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailID { get; set; }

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

        public OrderInvoiceDetail()
        {
            CreateTime=DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
