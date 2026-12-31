using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品品类属性基本信息
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class ProductTypeProperty : IEntity<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 属性ID
        /// </summary>
        public long PropertyID { get; set; }

        /// <summary>
        /// 商品类目Id 使用淘宝的Cid
        /// </summary>
        public long ProductTypeID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否颜色属性
        /// </summary>
        public bool IsColor { get; set; }

        /// <summary>
        /// 是否枚举属性 如果返回true，属性值是下拉框选择输入，如果返回false，属性值是用户自行手工输入。
        /// </summary>
        public bool IsEnum { get; set; }

        /// <summary>
        /// 在IsEnum是true的前提下，是否是卖家可以自行输入的属性
        /// （注：如果IsEnum返回false，该参数统一返回false）
        /// </summary>
        public bool IsInput { get; set; }

        /// <summary>
        /// 是否商品属性，这个属性只能放于发布商品时使用
        /// </summary>
        public bool IsItem { get; set; }

        /// <summary>
        /// 是否关键属性
        /// </summary>
        public bool IsKey { get; set; }

        /// <summary>
        /// 是否销售属性
        /// </summary>
        public bool IsSale { get; set; }

        /// <summary>
        /// 是否复选
        /// </summary>
        public bool IsMulti { get; set; }

        /// <summary>
        /// 是否必须
        /// </summary>
        public bool IsMust { get; set; }
        /// <summary>
        ///状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductTypeProperty()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
