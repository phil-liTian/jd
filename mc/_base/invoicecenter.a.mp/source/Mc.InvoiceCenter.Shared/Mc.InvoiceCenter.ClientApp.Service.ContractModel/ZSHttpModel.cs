using Mc.InvoiceCenter.Enum;
using System;
using System.Collections.Generic;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 北京中税接口参数实例
    /// </summary>

    #region 接口签到
    public class BaseRequest
    {
        /// <summary>
        /// mid
        /// </summary>
        public long mid { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string appId { get; set; }
        /// <summary>
        /// appSecret
        /// </summary>
        public string appSecret { get; set; }
        /// <summary>
        /// 盐值
        /// </summary>
        public string saltValue { get; set; }
        /// <summary>
        /// 开发者AppKey
        /// </summary>
        public string devAppKey { get; set; }
        /// <summary>
        /// 开发者AppSecret
        /// </summary>
        public string devAppSecret { get; set; }
        /// <summary>
        /// 预留字段
        /// </summary>
        public string other { get; set; }
    }

    public class SignInRequest : BaseRequest
    {

    }

    public class SignInResponse
    {
        /// <summary>
        /// 0 代表失败，1 代 表成功
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 获取到的 token 信 息
        /// </summary>
        public SignToken map { get; set; }
        public string message { get; set; }
    }

    public class SignToken
    {
        /// <summary>
        /// expires（超 时时间秒）
        /// </summary>
        public int expires { get; set; }
        /// <summary>
        /// nsrsbh（纳税人识别号）
        /// </summary>
        public string nsrsbh { get; set; }
        /// <summary>
        /// nsrmc（纳税人名称）
        /// </summary>
        public string nsrmc { get; set; }

        /// <summary>
        /// pkey（请求密钥）
        /// </summary>
        public string pkey { get; set; }

        /// <summary>
        /// 超时时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
    }
    #endregion

    #region 开具电子发票
    public class CreateBillRequest : BaseRequest
    {
        /// <summary>
        /// 业务单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 购方纳税人识别号(非必填)
        /// </summary>
        public string gfnsrsbh { get; set; }

        /// <summary>
        /// 购方纳税人名称(必填)
        /// </summary>
        public string gfmc { get; set; }

        /// <summary>
        /// 购方银行名称帐号(非必填)
        /// </summary>
        public string gfyhmczh { get; set; }

        /// <summary>
        /// 购方银行名称(非必填)
        /// </summary>
        public string gfyhmc { get; set; }

        /// <summary>
        /// 购方银行帐号(非必填)
        /// </summary>
        public string gfyhzh { get; set; }

        /// <summary>
        /// 购方地址电话(非必填)
        /// </summary>
        public string gfdzdh { get; set; }

        /// <summary>
        /// 价税金额合计(必填)
        /// </summary>
        public double jehj { get; set; }

        /// <summary>
        /// 商品列表(必填)
        /// </summary>
        public List<GoodItem> spobjs { get; set; }

        /// <summary>
        /// 购方电话(必填)
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 购方邮箱地址(非必填)
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 购方微信用户号(非必填)
        /// </summary>
        public string wechat { get; set; }

        /// <summary>
        /// 开票人(非必填)
        /// </summary>
        public string kpr { get; set; }

        /// <summary>
        /// 收款人(非必填)
        /// </summary>
        public string skr { get; set; }

        /// <summary>
        /// 复核人(非必填)
        /// </summary>
        public string fhr { get; set; }

        /// <summary>
        /// 备注(非必填)
        /// </summary>
        public string memo { get; set; }

        /// <summary>
        /// 发票类型(必填 默认 00XX0200)
        /// </summary>
        public string type { get; set; } = "00XX0200";

        /// <summary>
        /// 是否开含税票(必填 默认不含税传0  要开含税票1)
        /// </summary>
        public int taxType { get; set; } = 0;

        /// <summary>
        /// 区分网点开票人 标识(需要反馈是必传)
        /// </summary>
        public string kprId { get; set; }

        /// <summary>
        /// 开票成功需要推 送的地址
        /// </summary>
        public string sendUrl { get; set; }


        #region 销售方信息
        public SaleCompanyModel SaleCompany { get; set; }
        #endregion
        /// <summary>
        /// 开票备注
        /// </summary>
        public string InvoiceDesc { get; set; }
        /// <summary>
        /// 税收分类编码版本号
        /// </summary>
        public string TaxVersion { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public InvoiceType InvoiceType { get; set; }
        /// <summary>
        /// 线下车场订单号
        /// </summary>
        public List<string> OfflineOrderNos { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// 订单结束时间
        /// </summary>
        public DateTime OrderEndTime { get; set; }


        /// <summary>
        /// 照片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 照片Base64
        /// </summary>
        public string PhotoBase64 { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoicingType InvoicingType { get; set; } = InvoicingType.VATEI;
        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }
    }

    public class SaleCompanyModel
    {
        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 销方纳税人识别号
        /// </summary>
        public string SalesTaxNo { get; set; }

        /// <summary>
        /// 联系人/开票人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string LinkMobile { get; set; }

        /// <summary>
        /// 企业经营地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 银行账号
        /// </summary>
        public string BankNo { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 设备编号(税空盒子专用)
        /// </summary>
        public string DeviceNo { get; set; }

        /// <summary>
        /// 税控
        /// </summary>
        public int TaxControlType { get; set; }
        /// <summary>
        /// 税控
        /// </summary>
        public string TaxControlUrl { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string InvoiceDeviceType { get; set; }
        /// <summary>
        /// 发票种类编码
        /// </summary>
        public string InvoiceTypeCode { get; set; }
        /// <summary>
        /// 是否使用优惠政策
        /// </summary>
        public string PreferentialMark { get; set; }
        /// <summary>
        /// 税控盘编号
        /// </summary>
        public string TaxDiskNo { get; set; }
        /// <summary>
        /// 开票点编码
        /// </summary>
        public string InvoiceTerminalCode { get; set; }
        /// <summary>
        /// 组织机构编码
        /// </summary>
        public string OrgCode { get; set; }
        /// <summary>
        /// 地区编码
        /// </summary>
        public string RegionCode { get; set; }
        /// <summary>
        /// 法人名称
        /// </summary>
        public string LegalName { get; set; }
        /// <summary>
        /// 城市名称
        /// </summary>
        public string CityName { get; set; }
        /// <summary>
        /// 联系邮箱
        /// </summary>
        public string LinkEmail { get; set; }
    }


    /// <summary>
    /// 开票明细如有单价要求，传单价、数量为空即可，如若 没有单价要求，数量和单价都传空即可
    /// </summary>
    public class GoodItem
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
        public float slv { get; set; }
        /// <summary>
        /// (税额)
        /// </summary>
        public float se { get; set; }

    }


    public class CreateBillResponse
    {
        public int code { get; set; }
        public SerNoObj @object { get; set; }
        public string message { get; set; }
    }

    public class SerNoObj
    {
        public string id { get; set; }
    }
    #endregion

    #region 查询开票状态/结果
    public class QueryBillStatusRequest : BaseRequest
    {
        /// <summary>
        /// 开票结果 id
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string Nsrsbh { get; set; }
    }


    public class QueryBillStatusResponse
    {
        /// <summary>
        /// 0 代表异常反馈，3 代表成功，4 代表 开票中，6 代表开 票失败
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 开票反馈结果
        /// </summary>
        public KPJG map { get; set; }
        public string message { get; set; }
        /// <summary>
        /// 开票详情
        /// </summary>
        public KPXQ @object { get; set; }
    }

    public class KPJG
    {
        public string kpjg { get; set; }
    }

    public class KPXQ
    {
        public string kpr { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }
        public string kprId { get; set; }
    }

    #endregion

    #region 查询所有发票(分页)
    public class GetAllBillRequest : BaseRequest
    {
        /// <summary>
        /// 购买方纳税人识 别号
        /// </summary>
        public string gfsh { get; set; }

        /// <summary>
        /// 购买方名称
        /// </summary>
        public string gfmc { get; set; }

        /// <summary>
        /// 查询起始时间yyyy-MM-dd HH： mm：ss
        /// </summary>
        public DateTime? stime { get; set; }

        /// <summary>
        /// 查询终止时间yyyy-MM-dd HH： mm：ss
        /// </summary>
        public DateTime? etime { get; set; }

        /// <summary>
        /// 页号,从第 0 页开 始
        /// </summary>
        public int pageNumber { get; set; }

        /// <summary>
        /// 每页显示数量
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }

        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }
    }


    public class GetAllBillResponse
    {
        /// <summary>
        /// 0 代表失败，1 代 表成功
        /// </summary>
        public int code { get; set; }
        public string message { get; set; }
        /// <summary>
        /// 开票详情
        /// </summary>
        public List<Bill> @object { get; set; }
    }

    public class Bill
    {
        public Bill()
        {
            FileType = FileTypeEnum.PDFFileUrl;
            IsUsekprq = true;
        }
        /// <summary>
        /// 备注
        /// </summary>
        public string bz { get; set; }
        /// <summary>
        /// 开票人
        /// </summary>
        public string kpr { get; set; }
        /// <summary>
        /// 销方税号
        /// </summary>
        public string xfsh { get; set; }

        /// <summary>
        /// 销方名称
        /// </summary>
        public string xfmc { get; set; }

        /// <summary>
        /// 开票日期
        /// </summary>
        public DateTime kprq { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }
        /// <summary>
        /// 购方名称
        /// </summary>
        public string gfmc { get; set; }
        /// <summary>
        /// 购方税号
        /// </summary>
        public string gfsh { get; set; }
        /// <summary>
        /// 发票金额
        /// </summary>
        public string hjje { get; set; }
        /// <summary>
        /// 作废/红冲标志
        /// </summary>
        public string zfhc { get; set; }

        /// <summary>
        /// 金额合计
        /// </summary>
        public string jehj { get; set; }

        /// <summary>
        /// 税额合计
        /// </summary>
        public string sehj { get; set; }

        /// <summary>
        /// pdf文件路径
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 票通
        /// </summary>
        public string pdfurl { get; set; }
        /// <summary>
        /// 文件类型
        /// </summary>
        public FileTypeEnum FileType { get; set; }
        /// <summary>
        /// 文件内容
        /// </summary>
        public string FileContent { get; set; }
        /// <summary>
        /// 是否使用开票日期
        /// </summary>
        public bool IsUsekprq { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CheckCode { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public enum FileTypeEnum
    {
        /// <summary>
        /// 发票下载地址
        /// </summary>
        PDFFileUrl = 0,
        /// <summary>
        /// 发票文件-base64
        /// </summary>
        PDFFileBase64 = 1,
        /// <summary>
        /// 发票下载地址
        /// </summary>
        PDFFileDownload = 2
    }

    #endregion

    #region 查询发票信息
    public class GetBillRequest : BaseRequest
    {
        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string Nsrsbh { get; set; }
        /// <summary>
        /// 开票ID(开票平台返回)
        /// </summary>
        public string InvoiceID { get; set; }
        /// <summary>
        /// 组织机构编码
        /// </summary>
        public string OrgCode { get; set; }
    }

    public class GetBillResponse
    {
        /// <summary>
        /// 0 代表失败，1 代 表成功
        /// </summary>
        public int code { get; set; }
        public string message { get; set; }
        /// <summary>
        /// 开票详情
        /// </summary>
        public Bill @object { get; set; }
    }

    #endregion

    #region 统计发票信息
    public class GetBillReportRequest : BaseRequest
    {
        /// <summary>
        /// 开始时间(必传)
        /// </summary>
        public DateTime stime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? etime { get; set; }
    }

    public class GetBillReportResponse
    {
        /// <summary>
        /// 0 代表失败，1 代 表成功
        /// </summary>
        public int code { get; set; }
        public string message { get; set; }
        /// <summary>
        /// 详情
        /// </summary>
        public BillReport @object { get; set; }
    }

    public class BillReport
    {
        /// <summary>
        /// 开具总份数
        /// </summary>
        public string fs { get; set; }


        /// <summary>
        /// 金额合计
        /// </summary>
        public string jehj { get; set; }


        /// <summary>
        /// 税额合计
        /// </summary>
        public string sehj { get; set; }


        /// <summary>
        /// 价税合计
        /// </summary>
        public string jshj { get; set; }


        /// <summary>
        /// 开票纳税人合计
        /// </summary>
        public string nsrsum { get; set; }
    }
    #endregion

    #region 发票红冲记录
    public class RedBillRecordsRequest : BaseRequest
    {
        /// <summary>
        /// 0：待红冲,1:已红冲
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }

        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }

        /// <summary>
        /// 当前所在页(默认0)
        /// </summary>
        public int pageNo { get; set; }

        /// <summary>
        /// 每页显示数量(默认10)
        /// </summary>
        public int pageSize { get; set; }
    }

    public class RedBillRecordsResponse
    {
        /// <summary>
        /// 0 代表失败，1 代 表成功
        /// </summary>
        public int code { get; set; }
        public string message { get; set; }
        /// <summary>
        /// 开票详情
        /// </summary>
        public List<RedBillRecord> @object { get; set; }
    }


    public class RedBillRecord
    {
        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string nsrsbh { get; set; }
        /// <summary>
        /// 纳税人名称
        /// </summary>
        public string nsrmc { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string fpdm { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string fphm { get; set; }
        /// <summary>
        /// 红充状态
        /// </summary>
        public string status { get; set; }
    }

    #endregion

    #region 开票统一返回
    public class CreateInvoiceResponse
    {
        public CreateInvoiceResponse()
        {
            InvoiceNo = "";
            InvoiceCode = "";
            InvoiceCheckCode = "";
            InvoiceDate = null;
        }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string InvoiceNo { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string InvoiceCode { get; set; }
        /// <summary>
        /// 开票时间
        /// </summary>
        public DateTime? InvoiceDate { get; set; }
        /// <summary>
        /// 发票验证码
        /// </summary>
        public string InvoiceCheckCode { get; set; }
        /// <summary>
        /// 开票平台返回
        /// </summary>
        public string InvoiceID { get; set; }

        /// <summary>
        /// 发票PDF文件
        /// </summary>
        public string InvoicePdf { get; set; }
    }
    #endregion
}
