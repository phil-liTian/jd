package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:32
 * @desc : 文件描述
 */
public class SaleCompanyModel {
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
     * 银行名称
     */
    @JsonProperty("BankName")
    public String BankName;

    /**
     * 设备编号(税空盒子专用)
     */
    @JsonProperty("DeviceNo")
    public String DeviceNo;

    /**
     * 税控
     */
    @JsonProperty("TaxControlType")
    public int TaxControlType;

    /**
     * 税控
     */
    @JsonProperty("TaxControlUrl")
    public String TaxControlUrl;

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
     * 组织机构编码
     */
    @JsonProperty("OrgCode")
    public String OrgCode;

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
}
