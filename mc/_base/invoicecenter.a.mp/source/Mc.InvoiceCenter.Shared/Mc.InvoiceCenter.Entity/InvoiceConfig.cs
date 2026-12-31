using Mc.InvoiceCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.InvoiceCenter.Entity
{
    /// <summary>
    /// 发票基础配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements(Inherited = true)]
    public class InvoiceConfig : BaseEntity, IAutoIncr<long>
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
        /// 项目名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 开票业务名称
        /// </summary>
        public string BusinessTypeName { get; set; }

        /// <summary>
        /// 开票平台
        /// </summary>
        public InvoicePlatform Platform { get; set; }

        /// <summary>
        /// 开票平台名称
        /// </summary>
        public string PlatformName { get; set; }

        #region 发票平台接口调用账号信息
        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }

        /// <summary>
        /// 盐值
        /// </summary>
        public string SaltValue { get; set; }

        /// <summary>
        /// 平台编码
        /// </summary>
        public string PlatformCode { get; set; }
        #endregion

        #region 开票企业信息
        /// <summary>
        /// 企业信息
        /// </summary>
        public TaxCompany Company { get; set; }
        #endregion

        /// <summary>
        /// 账号是否合法
        /// </summary>
        public bool IsValidate { get; set; }

        /// <summary>
        /// 不合法原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 销方纳税人识别号
        /// </summary>
        public string SalesTaxNo { get; set; }

        /// <summary>
        /// 纳税人简称(企业简称)
        /// </summary>
        public string SalesTaxShorter { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string SalesTaxPhone { get; set; }

        /// <summary>
        /// 最大开票金额（元）
        /// </summary>
        public double MaxInvoiceAmount { get; set; }

        /// <summary>
        /// 微信开票平台配置
        /// </summary>
        public WxInvoiceConfig WxInvoiceConfig { get; set; }
        #region 限制开票时间 2019-05-13
        /// <summary>
        /// 是否开启开票时间限制
        /// </summary>
        public bool IsTimeLimited { get; set; }
        /// <summary>
        /// 类型 1：仅开具交易时间{}天内的订单发票
        /// 2：仅开具上月{}号之后的订单发票
        /// </summary>
        public int? TimeLimitedType { get; set; }
        /// <summary>
        /// 具体值
        /// </summary>
        public int? TimeLimitedValue { get; set; }
        #endregion

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessNumber { get; set; }

        /// <summary>
        /// 开票备注
        /// </summary>
        public string InvoiceDesc { get; set; }

        /// <summary>
        /// 开启备注
        /// </summary>
        public bool OpenRemark { get; set; } = false;
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 税收分类编码版本号
        /// </summary>
        public string TaxVersion { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public bool Email { get; set; } = false;
        /// <summary>
        /// 短信
        /// </summary>
        public bool SMS { get; set; } = false;
        /// <summary>
        /// 微信
        /// </summary>
        public bool WeChat { get; set; } = false;
        /// <summary>
        /// 支付宝
        /// </summary>
        public bool Alipay { get; set; } = false;
    }

    /// <summary>
    /// 票通企业信息
    /// </summary>
    [BsonIgnoreExtraElements(Inherited = true)]
    public class TaxCompany
    {
        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        [BsonIgnore]
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 销方纳税人识别号
        /// </summary>
        [BsonIgnore]
        public string SalesTaxNo { get; set; }

        /// <summary>
        /// 法人名称
        /// </summary>
        public string LegalName { get; set; }

        /// <summary>
        /// 地区编码
        /// </summary>
        public string RegionCode { get; set; }

        /// <summary>
        /// 城市名称
        /// </summary>
        public string CityName { get; set; }

        /// <summary>
        /// 联系人/开票人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系邮箱
        /// </summary>
        public string LinkEmail { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string LinkMobile { get; set; }

        /// <summary>
        /// 企业经营地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankName { get; set; }


        /// <summary>
        /// 银行账号
        /// </summary>
        public string BankNo { get; set; }

        /// <summary>
        /// 设别编号(税空盒子专用)
        /// </summary>
        public string DeviceNo { get; set; }

        /// <summary>
        /// 照片
        /// </summary>
        public string Photo { get; set; }

        [BsonIgnore]
        public string PhotoBase64 { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [BsonIgnore]
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [BsonIgnore]
        public string Secret { get; set; }

        /// <summary>
        /// 盐值
        /// </summary>
        [BsonIgnore]
        public string SaltValue { get; set; }

        /// <summary>
        /// 开发者AppKey
        /// </summary>
        public string DevAppKey { get; set; }

        /// <summary>
        /// 开发者AppSecret
        /// </summary>
        public string DevAppSecret { get; set; }

        /// <summary>
        /// 税控
        /// </summary>
        public int TaxControlType { get; set; }

        /// <summary>
        /// 税控url
        /// </summary>
        public string TaxControlUrl { get; set; }

        /// <summary>
        /// 开票人姓名
        /// </summary>
        public string KprName { get; set; }

        /// <summary>
        /// 收款人姓名
        /// </summary>
        public string SkrName { get; set; }

        /// <summary>
        /// 复核人姓名
        /// </summary>
        public string FhrName { get; set; }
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
        /// 支持开票类型
        /// </summary>
        public List<InvoicingType> InvoicingTypes { get; set; }
    }

    public class WxInvoiceConfig
    {
        /// <summary>
        /// 微信公众平台ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 微信开票平台标识
        /// </summary>
        public string S_pappid { get; set; }

        /// <summary>
        /// 是否设置商户联系方式
        /// </summary>
        public bool IsSetContract { get; set; }

        /// <summary>
        /// 微信开票模板ID
        /// </summary>
        public string WxInvoiceTemplateID { get; set; }
    }
}
