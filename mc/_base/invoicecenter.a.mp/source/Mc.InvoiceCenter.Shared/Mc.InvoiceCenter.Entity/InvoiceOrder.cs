using Mc.InvoiceCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.InvoiceCenter.Entity
{
    /// <summary>
    /// 发票订单信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvoiceOrder : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 开票业务名称
        /// </summary>
        public string BusinessTypeName { get; set; }

        /// <summary>
        /// 开票业务单号
        /// </summary>
        public string BusinessOrderNo { get; set; }


        /// <summary>
        /// 合并开票的订单数
        /// </summary>
        public int OrderNum { get; set; }

        /// <summary>
        /// 合计发票金额(分)
        /// </summary>
        public int InvoiceAmount { get; set; }

        /// <summary>
        /// 合并单据信息
        /// </summary>
        public List<BusinessOrder> OrderList { get; set; }

        /// <summary>
        /// 开票项目
        /// </summary>
        public List<InvoiceProject> ProjectList { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceType InvoiceType { get; set; }


        /// <summary>
        /// 开票平台
        /// </summary>
        public InvoicePlatform Platform { get; set; } = InvoicePlatform.ZS;

        /// <summary>
        /// 开票平台名称
        /// </summary>
        public string PlatformName { get; set; }

        /// <summary>
        /// 购方纳税人信息
        /// </summary>
        public TaxInfo Purchaser { get; set; }

        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 销方纳税人识别号
        /// </summary>
        public string SalesTaxNo { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatus InvoiceStatus { get; set; }

        /// <summary>
        /// 开票ID(开票平台返回)
        /// </summary>
        public string InvoiceID { get; set; }

        /// <summary>
        /// 发票详情
        /// </summary>
        public InvoiceDetail InvoiceDetail { get; set; }

        /// <summary>
        /// 微信插卡状态
        /// </summary>
        public WeChatCardStatus WxCardStatus { get; set; }

        /// <summary>
        /// 微信插卡详情
        /// </summary>
        public WeChatCardDetail WxCardDetail { get; set; }

        /// <summary>
        /// 邮件发送状态
        /// </summary>
        public EmailStatus EmailStatus { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 短信发送状态
        /// </summary>
        public SMSStatus SMSStatus { get; set; } = SMSStatus.UnAuth;
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 发票地址
        /// </summary>
        public string InvoiceUrl { get; set; }

        /// <summary>
        /// 发票地址
        /// </summary>
        public bool HasInvoiceUrl { get; set; } = false;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 开票时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InvoiceTime { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 订单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderEndTime { get; set; } = DateTime.Now;        

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessNumber { get; set; }

        /// <summary>
        /// RefId
        /// </summary>
        public string RefId { get; set; }
        /// <summary>
        /// 支付宝插卡状态
        /// </summary>
        public AliCardStatus AliCardStatus { get; set; } = AliCardStatus.UnAuth;
        /// <summary>
        /// 微信插卡状态
        /// </summary>
        public AliCardDetail AliCardDetail { get; set; } = new AliCardDetail();
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; } = 0;

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 开票用户类型
        /// </summary>
        public UserType UserType { get; set; } = UserType.CUser;

        /// <summary>
        /// 默认电子普票
        /// </summary>
        public InvoicingType InvoicingType { get; set; } = InvoicingType.VATEI;
    }

    #region 开票项目
    /// <summary>
    /// 开票项目
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InvoiceProject
    {
        /// <summary>
        /// （商品名称）【必填】
        /// </summary>
        public string spmc { get; set; }

        /// <summary>
        /// 商品编码(19编码)
        /// </summary>
        public long spbm { get; set; }

        /// <summary>
        /// 商品编码(非19位编码)
        /// </summary>
        public string spbm2 { get; set; }

        /// <summary>
        /// 分类编码
        /// </summary>
        public string flbm { get; set; }
        /// <summary>
        /// （规格型号） 
        /// </summary>
        public string ggxh { get; set; }
        /// <summary>
        /// （商品单位，如：件/个）
        /// </summary>
        public string dw { get; set; }
        /// <summary>
        /// l(商品数量) 
        /// </summary>
        public int sl { get; set; }
        /// <summary>
        /// (单价) 
        /// </summary>
        public double dj { get; set; }
        /// <summary>
        /// (金额)【必填】 
        /// </summary>
        public double je { get; set; }
        /// <summary>
        /// (税率)【必填】 
        /// </summary>
        public double slv { get; set; }

        /// <summary>
        /// (增值税税率)【必填,不开具该类型发票传入0】 
        /// </summary>
        public double zzslv { get; set; } = 0;
        /// <summary>
        /// (税额)
        /// </summary>
        public double se { get; set; }
    }
    #endregion

    #region 合并订单信息
    /// <summary>
    /// 合并订单信息
    /// </summary>
    public class BusinessOrder
    {
        /// <summary>
        /// 线上车场订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }

        /// <summary>
        /// 线下车场订单号
        /// </summary>
        public string OfflineOrderNo { get; set; }
    }
    #endregion

    #region 纳税信息
    /// <summary>
    /// 纳税信息
    /// </summary>
    public class TaxInfo
    {
        /// <summary>
        /// 发票抬头
        /// </summary>
        public string InvoiceTitle { get; set; }

        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string TaxPayerNo { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 开户行
        /// </summary>
        public string DepositBank { get; set; }

        /// <summary>
        /// 银行账户(账号)
        /// </summary>
        public string BankAccount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion

    #region 发票详情
    public class InvoiceDetail
    {
        /// <summary>
        /// 开票人
        /// </summary>
        public string Drawer { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string InvoiceNo { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string InvoiceCode { get; set; }

        /// <summary>
        /// 开票人ID
        /// </summary>
        public string DrawerID { get; set; }
        /// <summary>
        /// 发票验证码
        /// </summary>
        public string InvoiceCheckCode { get; set; }
    }
    #endregion

    #region 微信插卡详情
    public class WeChatCardDetail
    {
        /// <summary>
        /// 微信平台生成的发票ID
        /// </summary>
        public string WxInvoiceID { get; set; }

        /// <summary>
        /// 微信平台生成的发票code
        /// </summary>
        public string WxInvoiceCode { get; set; }

        /// <summary>
        /// 用户的OpenID
        /// </summary>
        public string OpenID { get; set; }
    }
    #endregion

    #region AliCardDetail
    /// <summary>
    /// 
    /// </summary>
    public class AliCardDetail
    {
        /// <summary>
        /// 
        /// </summary>
        public string UserID { get; set; }
    }
    #endregion
}
