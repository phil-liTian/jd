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
    /// 订单明细分账表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderDetailRebate : IEntity<long>, Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 对应分账表编号
        /// </summary>
        public string TradeRebateNo { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 分账退款表No, 仅当RebateRecordType=RebateReturn时有值
        /// </summary>
        public string TRReturnNo { get; set; }
        
        /// <summary>
        /// 分账记录明细类型
        /// </summary>
        public RebateRecordType RebateRecordType { get; set; }

        /// <summary>
        /// 分账方商户ID - 支付商户
        /// </summary>
        public long SubMchId { get; set; }

        /// <summary>
        /// 分账方商户ID -商城商户
        /// </summary>
        public long SubShopId { get; set; }

        /// <summary>
        /// 分账方商户名称
        /// </summary>
        public string SubMchName { get; set; }

        /// <summary>
        /// 分账方分账金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 分账方退款金额(由TradeRebateReturn对应退款Amount的之和)
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 是否为主账号
        /// </summary>
        public bool IsMainAccount { get; set; }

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
        /// 分账比例配置
        /// </summary>
        public OrderDetailRebate()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
