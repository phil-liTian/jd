using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 商品信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GoodsInfo : Extend, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 卡券规则Id
        /// </summary>
        public long CVRID { get; set; }
        /// <summary>
        /// 投放Id
        /// </summary>
        public long CouponPutId { get; set; }
        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }
        ///// <summary>
        ///// 类型
        ///// </summary>
        //public GoodsType Type { get; set; }
        /// <summary>
        /// 库存比例，相对于团购库存 （暂存1）
        /// </summary>
        public int StockRatio { get; set; }
        ///// <summary>
        ///// 已删除
        ///// </summary>
        //public bool IsDeleted { get; set; }

        /// <summary>
        /// 卡券类型id
        /// </summary>
        public int CardVoucherTypeID { get; set; }
        /// <summary>
        /// 券单价（分）
        /// </summary>
        public long CouponAmount { get; set; }
        /// <summary>
        /// 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
        /// </summary>
        public double MallCommissionRate { get; set; }

        public GoodsInfo()
        {
            StockRatio = 1;
        }

        #region 扩展
        #endregion
    }
}
