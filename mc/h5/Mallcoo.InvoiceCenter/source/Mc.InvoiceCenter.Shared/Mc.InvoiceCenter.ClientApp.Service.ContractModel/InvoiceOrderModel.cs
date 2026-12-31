using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class BaseRequestModel : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetSearchKey()
        {
            return "";
        }
    }
    #region 预下单接口DTO
    /// <summary>
    /// 
    /// </summary>
    public class CreateInvoiceOrderRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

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
        /// 业务编号
        /// </summary>
        public string Busnumber { get; set; }
        /// <summary>
        /// 合并单据信息
        /// </summary>
        public List<BusinessOrderModel> OrderList { get; set; }

        /// <summary>
        /// 开票项目
        /// </summary>
        public List<InvoiceProjectModel> ProjectList { get; set; }

        /// <summary>
        /// 返回地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 超时时间(分钟)
        /// </summary>
        public int ExpireMinutes { get; set; } = 10;
        /// <summary>
        /// 订单时间（最早：合并开票时间选择最早的的一笔订单时间，没有填写的情况下默认当前时间）
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// 订单结束时间
        /// </summary>
        public DateTime OrderEndTime { get; set; }
        /// <summary>
        /// RefID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 备用字段
        /// </summary>
        public string Other { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 开票用户类型
        /// </summary>
        public UserType UserType { get; set; } = UserType.CUser;
    }

    #region 开票项目
    /// <summary>
    /// 开票项目
    /// </summary>
    public class InvoiceProjectModel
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
        public string ggxh { get; set; } = "";
        /// <summary>
        /// （商品单位，如：件/个）
        /// </summary>
        public string dw { get; set; } = "";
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
    public class BusinessOrderModel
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

    public class CreateInvoiceOrderResponse : ResponseModel<CreateInvoiceOrderModel>
    {

    }


    public class CreateInvoiceOrderModel
    {
        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BusinessOrderNo { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 状态 1:预下单成功 2:开票中 3:开票成功
        /// </summary>
        public int InvoiceStatus { get; set; }
    }
    #endregion

    #region 查询开票信息
    /// <summary>
    /// 
    /// </summary>
    public class QueryInvoiceOrderRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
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
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        
    }

    public class QueryInvoiceOrderResponse : ResponseModel<InvoiceOrderModel>
    {
       
    }

    public class InvoiceOrderModel
    {
        /// <summary>
        /// 发票单编码
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

        public string BusinessType_S
        {
            get
            {
                return this.BusinessType.GetDesc();
            }
        }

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

        public string InvoiceAmount_S
        {
            get
            {
                return ((double)InvoiceAmount / 100).ToString("F2").Replace(".00", "");
            }
        }

        /// <summary>
        /// 开票项目
        /// </summary>
        public List<InvoiceProjectModel> ProjectList { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatus InvoiceStatus { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public string InvoiceStatus_S
        {
            get
            {
                return this.InvoiceStatus.GetDesc();
            }
        }

        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 购方纳税人名称
        /// </summary>
        public string BuyerTaxName { get; set; }

        /// <summary>
        /// 开票时间
        /// </summary>
        public DateTime InvoiceTime { get; set; }

        /// <summary>
        /// 微信插卡状态
        /// </summary>
        public WeChatCardStatus WxCardStatus { get; set; }

        public string WxCardStatus_S
        {
            get
            {
                return this.WxCardStatus.GetDesc();
            }
        }

        /// <summary>
        /// 邮件发送状态
        /// </summary>
        public EmailStatus EmailStatus { get; set; }

        public string EmailStatus_S
        {
            get
            {
                return this.EmailStatus.GetDesc();
            }
        }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 发票地址
        /// </summary>
        public string InvoiceUrl { get; set; }

        /// <summary>
        /// 业务地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 过期时间小时
        /// </summary>
        public int ExpiredHour { get; set; }

        /// <summary>
        /// 过期时间分钟
        /// </summary>
        public int ExpiredMin { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool HasInvoiceUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Platform { get; set; }

        /// <summary>
        /// 支持的发票类型
        /// </summary>
        public List<KeyValue<int,string>> InvoicingTypes { get; set; }

        /// <summary>
        /// 开具发票的发票类型
        /// </summary>
        public InvoicingType? InvoicingType { get; set; }

        public string InvoicingType_S
        {
            get
            {
                if (InvoicingType.HasValue)
                    return this.InvoicingType.Value.GetDesc();
                return "";
            }
        }
    }


    public class QueryInvoiceOrderListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 页容量
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 
        /// </summary>
        public string RefId { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType? BusinessType { get; set; }

        /// <summary>
        /// 开票商户ID
        /// </summary>
        public long? ShopID { get; set; }
    }


    public class QueryInvoiceOrderListResponse : ResponseModel<List<InvoiceOrderLModel>>
    {
    }

    public class InvoiceOrderLModel
    {
        /// <summary>
        /// 发票单编码
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

        public string BusinessType_S
        {
            get
            {
                return this.BusinessType.GetDesc();
            }
        }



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

        public string InvoiceAmount_S
        {
            get
            {
                return ((double)InvoiceAmount / 100).ToString("F2").Replace(".00", "");
            }
        }

        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatus InvoiceStatus { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public string InvoiceStatus_S
        {
            get
            {
                if (this.InvoiceStatus == InvoiceStatus.PreOrderSuccess)
                {
                    return "待填写开票信息";
                }
                return this.InvoiceStatus.GetDesc();
            }
        }

        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 购方纳税人名称
        /// </summary>
        public string BuyerTaxName { get; set; }

        /// <summary>
        /// 开票时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
    #endregion

    #region 开票接口DTO
    /// <summary>
    /// 开具发票请求
    /// </summary>
    public class OpenInvoiceRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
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

        #region 发票申请其他信息
        /// <summary>
        /// 发票类型
        /// </summary>
        public int InvoiceType { get; set; }

        /// <summary>
        /// 购方纳税人信息
        /// </summary>
        public TaxInfoModel Purchaser { get; set; }
        #endregion

        /// <summary>
        /// 默认电子普票
        /// </summary>
        public InvoicingType InvoicingType { get; set; } = InvoicingType.VATEI;

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
    }

    #region 纳税信息
    /// <summary>
    /// 纳税信息
    /// </summary>
    public class TaxInfoModel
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

    public class OpenInvoiceResponse : ResponseModel<OpenInvoiceModel>
    {
    }

    public class OpenInvoiceModel
    {
        public long OrderID { get; set; }

        public string InvoiceID { get; set; }
    }
    #endregion

    #region 查询开票状态接口DTO
    public class QueryInvoiceStatusRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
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
    }
    #endregion

    #region 开票申请回调
    public class OpenInvoiceNotifyRequest : RequestModel
    {
        /// <summary>
        /// 查询开票结果唯一标识 invguid与orderNo 必传其一
        /// </summary>
        public string invguid { get; set; }

        /// <summary>
        /// 流水号  invguid与orderNo 必传其一
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 开票人ID
        /// </summary>
        public string kprId { get; set; }

        /// <summary>
        /// 开票状态 2：成功 3：失败
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string reson { get; set; }

        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }

        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }

        /// <summary>
        /// pdfurl
        /// </summary>
        public string url { get; set; }

        /// <summary>
        /// 中税ukey pdfurl
        /// </summary>
        public string pdfUrl { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        public FileTypeEnum fileType { get; set; } = FileTypeEnum.PDFFileUrl;
    }

    public class OpenInvoiceNotifyResponse : NoSerResponseModel
    {

    }
    #endregion

    #region 更新邮箱及状态
    /// <summary>
    /// 更新邮箱及状态Request
    /// </summary>
    public class SendEmailRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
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
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }
    #endregion

    #region 更新邮箱及状态
    /// <summary>
    /// 更新邮箱及状态Request
    /// </summary>
    public class WxAuthRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 1:授权成功  0：拒绝授权
        /// </summary>
        public int AuthStatus { get; set; }
    }
    #endregion
}
