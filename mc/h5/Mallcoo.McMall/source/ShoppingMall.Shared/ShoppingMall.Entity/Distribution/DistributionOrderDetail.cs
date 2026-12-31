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
    /// 分销订单明细表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DistributionOrderDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        public long OrderID { get; set; }

        public long OrderDetailID { get; set; }

        /// <summary>
        /// 分销订单类型
        /// </summary>
        public DOrderDetailType DOrderDetailType { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 下单用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>
        public string DOrderNo { get; set; }
        
        /// <summary>
        /// 分销交易单号
        /// </summary>
        public string DTradeNo { get; set; }

        /// <summary>
        /// 是否开启单人分佣奖励上限
        /// </summary>
        public bool IsOpenUserCap { get; set; }

        #region 分销活动信息

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 分销活动内容ID
        /// </summary>
        public long DItemID { get; set; }

        /// <summary>
        /// 佣金计算方式
        /// </summary>
        public CommissionType CommissionType { get; set; }

        /// <summary>
        /// 佣金比例- 用于记录
        /// </summary>
        public double DItemRate { get; set; }

        /// <summary>
        /// 佣金金额 - 用于记录
        /// </summary>
        public decimal DItemAmount { get; set; }

        #endregion

        #region 佣金

        /// <summary>
        ///计算出来的sku单数量的佣金
        ///佣金方式为按比例： 则value= 销售价  * 比例
        ///佣金方式为按金额： 则value= DItemAmount 
        /// </summary>
        public decimal PerDisAmount { get; set; }

        /// <summary>
        /// 佣金总计
        /// 佣金方式为按金额： 则value= PerDisAmount * 购买数量
        /// </summary>
        public decimal TotalDisAmount { get; set; }

        /// <summary>
        /// 支付佣金 - 每次退款成功后，都需要扣除
        /// </summary>
        public decimal SubDisAmount { get; set; }

        /// <summary>
        /// 退款佣金- 每次退款成功后，都需要增加
        /// </summary>
        public decimal BackDisAmount { get; set; }

        #endregion

        /// <summary>
        /// 分销订单明细状态
        /// </summary>
        public DOrderDetailStatus DOrderDetailStatus { get; set; }

        /// <summary>
        /// 是否为有效的分销订单，如果为true，则表示需要分佣给分销员，否则则为一些异常或者触发限制的数据
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 描述字段 - 用于记录分佣失败的原因
        /// </summary>
        public string Comment { get; set; }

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
        public DistributionOrderDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
            IsValid = true;
        }
    }
}
