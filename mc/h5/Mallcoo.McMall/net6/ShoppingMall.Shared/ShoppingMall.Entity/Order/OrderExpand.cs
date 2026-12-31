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
    /// 订单拓展表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderExpand : Repository.IEntity.IAutoIncr<long>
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
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 开票状态 暂时用于公共商品库订单 线上开发票
        /// </summary>
        public InvoiceStatusEnum InvoiceStatus { get; set; }

        /// <summary>
        /// 开票成功等待通知
        /// </summary>
        public bool WaitInvoiceNotify { get; set; }

        /// <summary>
        /// 开票失败原因
        /// </summary>
        public string InvoiceFailMsg { get; set; }

        /// <summary>
        /// 开票订单号
        /// </summary>
        public string InvoiceNo { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        #region 卡券类商品解冻时效

        /// <summary>
        /// 卡券类商品解冻时效 类型, 若是交易成功后解冻 忽略售后的情况，若核销后解冻，需考虑售后取消后商品还未核销的情况
        /// </summary>
        public ThawTypeEnum ThawType { get; set; }

        /// <summary>
        /// 交易完成后多少日解冻
        /// </summary>
        public int ThawDelayDays { get; set; }

        #endregion

        #region 预算控制
        /// <summary>
        /// 预算控制开关（true：开启，false：关闭）
        /// </summary>
        public bool OpenBudgetControl { get; set; }

        /// <summary>
        /// 预算占用金额
        /// </summary>
        public double BudgetAmount { get; set; }

        /// <summary>
        /// 预算返还金额
        /// </summary>
        public double ReturnBudgetAmount { get; set; }
        #endregion

        /// <summary>
        /// 是否为商场自营商户
        /// </summary>
        public bool IsMallShop { get; set; }


        /// <summary>
        /// 充值信息--福禄商品/橙券
        /// </summary>
        public ProductRecharge Recharge { get; set; }

        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }
        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }


        /// <summary>
        /// 是否支持线上开发票 true表示支持（提交开票请求时记录）
        /// 若为空表示历史记录需要实时去查
        /// </summary>
        public bool? IsSupportInvoice { get; set; }

        /// <summary>
        /// 是否支持 线上开增值税开票（提交开票请求时记录）
        /// 若为空表示历史记录需要实时去查
        /// </summary>
        public bool? IsSupportVAT { get; set; }

        /// <summary>
        /// 商铺是否支持开票
        /// </summary>
        public bool? ShopSupportInvoice { get; set; }

        /// <summary>
        /// 是否支持填写增值税开票
        /// </summary>
        public bool? ShopSupportVATInvoice { get; set; }

        /// <summary>
        /// 订单确认收货或提货成功即可开票
        /// </summary>
        public bool? ShopInvoiceAfterOrder { get; set; }

        /// <summary>
        /// 是否支持卡券类商品开票
        /// </summary>
        public bool? ShopSupportCouponInvoice { get; set; }


        /// <summary>
        /// 下游分销商 单号（橙券）
        /// </summary>
        public string DownstreamOrderNo { get; set; }

        /// <summary>
        /// 上游实际扣款金额（橙券）
        /// </summary>
        public decimal UpstreamConsume { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderExpand()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }

    /// <summary>
    /// 充值信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductRechargeItem
    {

        /// <summary>
        /// 字段描述
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 字段名
        /// </summary>
        public string Code { get; set; }


        /// <summary>
        /// 字段值
        /// </summary>
        public string Value { get; set; }
    }

    /// <summary>
    /// 充值信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductRecharge
    {
        /// <summary>
        /// 充值信息
        /// </summary>
        public List<ProductRechargeItem> RechargeList { get; set; }

        /// <summary>
        /// 充值类型 1 卡密 2 直充 3 话费
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string ThirdOrderNo { get; set; }

        /// <summary>
        /// 运营商流水号
        /// </summary>
        public string OperatorSerialNumber { get; set; }

        /// <summary>
        /// 卡密相关
        /// </summary>
        public List<Card> Cards { get; set; }

        /// <summary>
        /// 充值账号--橙券
        /// </summary>
        public string RechargeNumger { get; set; }

    }

    /// <summary>
    /// 卡信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Card
    {

        /// <summary>
        /// 卡类型 0 普通卡密 1 二维码  2 短链
        /// </summary>
        public int CardType { get; set; }

        /// <summary>
        /// 卡编号
        /// </summary>
        public string CardNumber { get; set; }
        /// <summary>
        /// 卡编号
        /// </summary>
        public string CardPwd { get; set; }

        /// <summary>
        /// 卡密有效期 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string CardDeadline { get; set; }
    }
}
