package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 16:05
 * @desc : 文件描述
 */
public class InvoiceConfig_CEModel {

    /**
     * 配置ID
     */
    public Long id;

    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    public long MallID;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType")
    public int BusinessType;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessTypeName")
    public String BusinessTypeName;

    /**
     * 开票平台
     */
    @JsonProperty("Platform")
    public int Platform;


    /**
     * 开票平台
     */
    @JsonProperty("PlatformName")
    public String PlatformName;

    /**
     * 账号
     */
    @JsonProperty("Account")
    public String Account;

    /**
     * 密码
     */
    @JsonProperty("Secret")
    public String Secret;

    /**
     * 盐值
     */
    @JsonProperty("SaltValue")
    public String SaltValue;

    /**
     * 开发者AppKey
     */
    @JsonProperty("DevAppKey")
    public String DevAppKey;

    /**
     * 开发者AppSecret
     */
    @JsonProperty("DevAppSecret")
    public String DevAppSecret;

    /**
     * 销方纳税人名称
     */
    @JsonProperty("SalesTaxName")
    public String SalesTaxName;

    /**
     * 销方纳税人识别号
     */
    @JsonProperty("SalesTaxNo")
    public String SalesTaxNo;

    /**
     * 最大开票金额（元）
     */
    @JsonProperty("MaxInvoiceAmount")
    public double MaxInvoiceAmount;

    /**
     * 联系人/开票人
     */
    @JsonProperty("LinkMan")
    public String LinkMan;

    /**
     * 联系电话
     */
    @JsonProperty("LinkMobile")
    public String LinkMobile;

    /**
     * 企业经营地址
     */
    @JsonProperty("Address")
    public String Address;

    /**
     * 银行账号
     */
    @JsonProperty("BankNo")
    public String BankNo;

    /**
     * 设备编号(税空盒子专用)
     */
    @JsonProperty("DeviceNo")
    public String DeviceNo;

    /**
     * 开票人姓名
     */
    @JsonProperty("KprName")
    public String KprName;

    /**
     * 收款人姓名
     */
    @JsonProperty("SkrName")
    public String SkrName;

    /**
     * 复核人姓名
     */
    @JsonProperty("FhrName")
    public String FhrName;

    /**
     * 是否开启开票时间限制
     */
    @JsonProperty("IsTimeLimited")
    public boolean IsTimeLimited;

    /**
     * 类型 1：仅开具交易时间{}天内的订单发票 2：仅开具上月{}号之后的订单发票
     */
    @JsonProperty("TimeLimitedType")
    public Integer TimeLimitedType;

    /**
     * 具体值
     */
    @JsonProperty("TimeLimitedValue")
    public Integer TimeLimitedValue;

    /**
     * 税控
     */
    @JsonProperty("TaxControlType")
    public int TaxControlType;

    /**
     * 税控URL
     */
    @JsonProperty("TaxControlUrl")
    public String TaxControlUrl;

    /**
     * 开票备注
     */
    @JsonProperty("InvoiceDesc")
    public String InvoiceDesc;

    /**
     * 业务编号
     */
    @JsonProperty("Busnumber")
    public String Busnumber;

    /**
     * 设备类型
     */
    @JsonProperty("InvoiceDeviceType")
    public String InvoiceDeviceType;

    /**
     * 发票种类编码
     */
    @JsonProperty("InvoiceTypeCode")
    public String InvoiceTypeCode;

    /**
     * 是否使用优惠政策
     */
    @JsonProperty("PreferentialMark")
    public String PreferentialMark;

    /**
     * 税控盘编号
     */
    @JsonProperty("TaxDiskNo")
    public String TaxDiskNo;

    /**
     * 开票点编码
     */
    @JsonProperty("InvoiceTerminalCode")
    public String InvoiceTerminalCode;

    /**
     * 是否开启备注
     */
    @JsonProperty("OpenRemark")
    public boolean OpenRemark = false;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    public String Remark;

    /**
     * 税收分类编码版本号
     */
    @JsonProperty("TaxVersion")
    public String TaxVersion;

    /**
     * 组织机构编码
     */
    @JsonProperty("OrgCode")
    public String OrgCode;

    /**
     * 发票类型
     */
    @JsonProperty("InvoicingTypes")
    public List<Integer> InvoicingTypes;

    /**
     * 地区编码
     */
    @JsonProperty("RegionCode")
    public String RegionCode;

    /**
     * 法人名称
     */
    @JsonProperty("LegalName")
    public String LegalName;

    /**
     * 城市名称
     */
    @JsonProperty("CityName")
    public String CityName;

    /**
     * 联系邮箱
     */
    @JsonProperty("LinkEmail")
    public String LinkEmail;

    /**
     * 照片
     */
    @JsonProperty("Photo")
    public String Photo;

    /**
     * 照片Base64
     */
    @JsonProperty("PhotoBase64")
    public String PhotoBase64;

    /**
     * 银行名称
     */
    @JsonProperty("BankName")
    public String BankName;

    /**
     * 不动产信息
     */
    public RealPropertyRentInfoDto realPropertyRentInfo;
}
