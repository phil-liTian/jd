using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 分销交易表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionTrade : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销交易单号
        /// </summary>
        public string DTradeNo { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销员ID - 取第三方用户ID
        /// 商场、商户店员，取MP后台的用户ID
        /// 用户分销员，分销人的UID
        /// 不同的分销员类型，该DistributerID可能会存在重复
        /// </summary>
        public long DistributerID { get; set; }

        /// <summary>
        /// 分销员编号 - 不同的分销员类型时，需要保证No唯一
        /// 建立唯一索引
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销员类型
        /// </summary>
        public DistributerType DistributerType { get; set; }

        /// <summary>
        /// 分销订单编号
        /// </summary>
        public string DOrderNo { get; set; }

        /// <summary>
        /// 下单用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 佣金总计 - 生成后永远不动,仅统计disOrderDetail.IsValid = true的TotalDisAmount
        /// </summary>
        public decimal TotalDisAmount { get; set; }

        /// <summary>
        /// 实付佣金- 每次退款成功后都需要扣除
        /// </summary>
        public decimal SubDisAmount { get; set; }
        
        /// <summary>
        /// 退款佣金- 每次退款成功后都需要增加
        /// </summary>
        public decimal BackDisAmount { get; set; }

        /// <summary>
        /// 分销交易单状态
        /// </summary>
        public DTradeStatus DTradeStatus { get; set; }

        #region 调Transfer接口字段

        /// <summary>
        /// 是否创建了TransferOrder， 创建失败后不会再重试，会等到最后解冻佣金时，重新创建
        /// </summary>
        public bool IsCreateTransferOrder { get; set; }

        /// <summary>
        /// 创建TranferOrder失败的原因，当且仅当IsCreateTransferOrder为false时有值
        /// </summary>
        public string CreateFailReason { get; set; }

        /// <summary>
        /// 付款中心订单号
        /// </summary>
        public string TransferOrderId { get; set; }

        #endregion

        /// <summary>
        /// 解冻时间，即佣金发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReleaseTime { get; set; }

        /// <summary>
        /// 提现时间， 有提现回调回写
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? WithdrawTime { get; set; }

        /// <summary>
        /// 操作版本号
        /// </summary>
        public int Version { get; set; }

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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

        /// <summary>
        /// 构造函数
        /// </summary>
        public DistributionTrade()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}
