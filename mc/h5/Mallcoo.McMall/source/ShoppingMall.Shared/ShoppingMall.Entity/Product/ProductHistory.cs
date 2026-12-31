using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品变更历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductHistory : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 原始商品信息
        /// </summary>
        public Product OldProduct { get; set; }

        /// <summary>
        /// 原始属性信息
        /// </summary>
        public List<ProductProperty> OldProductProperty { get; set; }

        /// <summary>
        /// 原始属性值信息
        /// </summary>
        public List<ProductPropertyValue> OldProductPropertyValue { get; set; }

        /// <summary>
        /// 原始商品规格
        /// </summary>
        public List<ProductSpec> OldProductSpecList { get; set; }

        /// <summary>
        /// 原始商品规格费用方式
        /// </summary>
        public List<ProductSpecExpenses> OldProductSpecExpensesList { get; set; }

        /// <summary>
        /// 新商品信息
        /// </summary>
        public Product NewProduct { get; set; }

        /// <summary>
        /// 新属性信息
        /// </summary>
        public List<ProductProperty> NewProductProperty { get; set; }

        /// <summary>
        /// 新属性值信息
        /// </summary>
        public List<ProductPropertyValue> NewProductPropertyValue { get; set; }

        /// <summary>
        /// 新商品规格
        /// </summary>
        public List<ProductSpec> NewProductSpecList { get; set; }

        /// <summary>
        /// 新商品规格费用方式
        /// </summary>
        public List<ProductSpecExpenses> NewProductSpecExpensesList { get; set; }
        
        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductHistory()
        {
            CreateTime = DateTime.Now;

            OldProductSpecList = null;
            OldProductSpecExpensesList = null;
            NewProductSpecList = null;
            NewProductSpecExpensesList = null;

        }
    }
}
