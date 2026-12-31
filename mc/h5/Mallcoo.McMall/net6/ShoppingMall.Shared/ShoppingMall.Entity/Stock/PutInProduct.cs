using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 库存投放表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PutInProduct : Repository.IEntity.IAutoIncr<long>
    {
        public long ID { get ; set ; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 投放类型  0 无意义 1 秒杀
        /// </summary>
        public PutTypeEnum PutType { get; set; }

        /// <summary>
        /// 商品来源 0 无意义 1 自建 2 公共
        /// </summary>
        public ProductSource ProductSource { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }
        /// <summary>
        /// 商品prduct_spec表id
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 秒杀商品所占库存
        /// </summary>
        public long StoreCount { get; set; }
        /// <summary>
        /// 秒杀商品剩余库存
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 第三方id 如秒杀活动Id
        /// </summary>
        public string ThirdID { get; set; }
        /// <summary>
        /// 第三方名称 如秒杀活动名称
        /// </summary>
        public string ThirdName { get; set; }

        /// <summary>
        /// 子项ID 比如 秒杀活动 商品子集 ID 自定义 单个活动内唯一 
        /// </summary>
        //public byte[] ChildId { get; set; }

        /// <summary>
        /// 子项ID 比如 秒杀活动 商品子集 ID 自定义 单个活动内唯一 
        /// </summary>
        public string ChildItemId { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人Id
        /// </summary>
        public long CreatorId { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }


        #endregion
    }
}
