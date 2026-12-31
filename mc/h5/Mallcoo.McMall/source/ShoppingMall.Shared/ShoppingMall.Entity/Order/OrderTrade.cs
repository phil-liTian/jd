using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单交易
    /// </summary>
    public class OrderTrade : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单流水号（支付用）
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付中心的支付单ID（在创建支付单成功后，此列有值）
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台支付交易号
        /// </summary>
        public string PaymentTradeNo { get; set; }
        
        /// <summary>
        /// 订单支付状态(会出现Unpay | Payed | RefundAudited | RefundSuccess)
        /// </summary>
        public OrderPayStatus OrderPayStatus { get; set; }
        
        /// <summary>
        /// 订单类别
        /// </summary>
        public OrderMode OrderMode { get; set; }

        /// <summary>
        /// 是否合单支付- 需要后台开启才可以走合单支付
        /// </summary>
        public bool IsCombinePay { get; set; }

        /// <summary>
        /// 总金额：sum（ProductSpecExpenses.SumPrice）
        /// 记录未转化成积分的金额
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 实际销售金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 实际抵扣积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 支付平台返回的支付金额
        /// </summary>
        public decimal PayPrice { get; set; }

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 积分抵扣（true：使用了积分抵扣，false：没使用）
        /// </summary>
        public bool MemberPay { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayDateTime { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public OrderProcessState OrderProcessState { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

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

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderTrade()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
