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
    /// 用户端商品分组
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomerCategory : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 客户端商品类目主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 是否为父级节点
        /// </summary>
        public bool IsParent { get; set; }

        /// <summary>
        /// 商品类目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父级商品类目ID 第一级 ParentID=0
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 推荐位 图片
        /// </summary>
        public string Picture { get; set; }
        
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否支持跳转其他链接（true：支持）
        /// </summary>
        public bool IsSupportJumpOtherUrl { get; set; }

        /// <summary>
        /// 推荐位 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 链接的商品分类ID（有值时，表示是从公共商品库自动创建过来的）
        /// </summary>
        public long LinkedID { get; set; }

        /// <summary>
        /// 是否为精选分类（true：是精选分类，false：不是精选分类）
        /// </summary>
        public bool IsChosen { get; set; }

        /// <summary>
        /// 精选分类排序（当此分类为“精选分类”时，排序有效）
        /// </summary>
        public int ChosenRank { get; set; }

        /// <summary>
        /// 是否开启销售渠道
        /// </summary>
        public bool OpenDeliveryChannel { get; set; }

        /// <summary>
        /// 销售渠道
        /// </summary>
        public List<int> DeliveryChannels { get; set; }

        /// <summary>
        /// 商品分类来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomerCategory()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
