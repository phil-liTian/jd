using MongoDB.Bson;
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
    /// 规格券表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SpecCoupon : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 规格ID,
        /// </summary>
        public long SpecID { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 操作库存，仅记录最近一次的操作库存，每次都需要清零
        /// 1. 如果为正数且PutInID==0 表示新增；
        /// 2. 如果为正数且PutInID > 0 表示更新投放+；
        /// 3. 如果为负数且PutInID > 0 表示更新投放-；
        /// 4. 如果Status=-1, 表示删除投放;
        /// 5. 如果不作任何操作时，需要标记为0
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool ExpireAutoRefund { get; set; }

        /// <summary>
        /// 随意退
        /// </summary>
        public bool AnyRefund { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        ///  券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 状态，如果传入删除时表示需要删除投放
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 商品电子券类型，用户标识是商家券商品，还是商场券商品
        /// </summary>
        public ProductCouponType ProductCouponType { get; set; }

        /// <summary>
        /// 投放渠道 为0时表示 25 (历史数据问题)
        /// </summary>
        public long PutInChannelID { get; set; }

        public SpecCoupon()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
