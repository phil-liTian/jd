using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 交易分账退还表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TradeRebateReturn : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 交易分账ID
        /// </summary>
        public long TradeRebateID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long OrderReturnID { get; set; }

        /// <summary>
        /// 退单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 退款No
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 关联的OrderReturn退款单号,一般用于京东速配运费合单退款时，需要支持
        /// </summary>
        public string RefRefundNo { get; set; }

        /// <summary>
        /// 分账退还单号
        /// </summary>
        public string TRReturnNo { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 分账退还状态
        /// </summary>
        public TRReturnStatus TRReturnStatus { get; set; }

        /// <summary>
        /// 分账退还类型
        /// </summary>
        public TRReturnType TRReturnType { get; set; }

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
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 分账比例退还配置
        /// </summary>
        public TradeRebateReturn()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }

    public enum TRReturnType
    {
        /// <summary>
        /// 商户订单交易
        /// </summary>
        Shop = 1,

        /// <summary>
        /// 京东速配运费
        /// </summary>
        JDSendPostFee = 2
    }
}
