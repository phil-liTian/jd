package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import com.jd.mallcoo.invoicecenter.common.enums.InvoicingTypeEnum;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 15:29
 * @desc : 开票企业信息
 */
public class TaxCompany {

    /**
     * 法人名称
     */
    @Field("LegalName")
    private String LegalName;

    /**
     * 地区编码
     */
    @Field("RegionCode")
    private String RegionCode;

    /**
     * 城市名称
     */
    @Field("CityName")
    private String CityName;

    /**
     * 联系人/开票人
     */
    @Field("LinkMan")
    private String LinkMan;

    /**
     * 联系邮箱
     */
    @Field("LinkEmail")
    private String LinkEmail;

    /**
     * 联系电话
     */
    @Field("LinkMobile")
    private String LinkMobile;

    /**
     * 企业经营地址
     */

    @Field("Address")
    private String Address;

    /**
     * 银行账号
     */
    @Field("BankNo")
    private String BankNo;

    /**
     * 银行
     */
    @Field("BankName")
    private String BankName;

    /**
     * 设别编号(税空盒子专用)
     */
    @Field("DeviceNo")
    private String DeviceNo;

    /**
     * 照片
     */
    @Field("Photo")
    private String Photo;

    @Transient
    private String PhotoBase64;

    /**
     * 开发者AppKey
     */
    @Field("DevAppKey")
    private String DevAppKey;

    /**
     * 开发者AppSecret
     */
    @Field("DevAppSecret")
    private String DevAppSecret;

    /**
     * 税控
     */
    @Field("TaxControlType")
    private int TaxControlType;

    /**
     * 税控url
     */
    @Field("TaxControlUrl")
    private String TaxControlUrl;

    /**
     * 开票人姓名
     */
    @Field("KprName")
    private String KprName;

    /**
     * 收款人姓名
     */
    @Field("SkrName")
    private String SkrName;

    /**
     * 复核人姓名
     */
    @Field("FhrName")
    private String FhrName;
    /**
     * 设备类型
     */
    @Field("InvoiceDeviceType")
    private String InvoiceDeviceType;
    /**
     * 发票种类编码
     */
    @Field("InvoiceTypeCode")
    private String InvoiceTypeCode;
    /**
     * 是否使用优惠政策
     */
    @Field("PreferentialMark")
    private String PreferentialMark;
    /**
     * 税控盘编号
     */
    @Field("TaxDiskNo")
    private String TaxDiskNo;
    /**
     * 开票点编码
     */
    @Field("InvoiceTerminalCode")
    private String InvoiceTerminalCode;
    /**
     * 组织机构编码
     */
    @Field("OrgCode")
    private String OrgCode;

    /**
     * 支持开票类型
     */
    @Field("InvoicingTypes")
    private List<Integer> InvoicingTypes;

    public String getLegalName() {
        return LegalName;
    }

    public void setLegalName(String legalName) {
        LegalName = legalName;
    }

    public String getRegionCode() {
        return RegionCode;
    }

    public void setRegionCode(String regionCode) {
        RegionCode = regionCode;
    }

    public String getCityName() {
        return CityName;
    }

    public void setCityName(String cityName) {
        CityName = cityName;
    }

    public String getLinkMan() {
        return LinkMan;
    }

    public void setLinkMan(String linkMan) {
        LinkMan = linkMan;
    }

    public String getLinkEmail() {
        return LinkEmail;
    }

    public void setLinkEmail(String linkEmail) {
        LinkEmail = linkEmail;
    }

    public String getLinkMobile() {
        return LinkMobile;
    }

    public void setLinkMobile(String linkMobile) {
        LinkMobile = linkMobile;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getBankNo() {
        return BankNo;
    }

    public void setBankNo(String bankNo) {
        BankNo = bankNo;
    }

    public String getDeviceNo() {
        return DeviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        DeviceNo = deviceNo;
    }

    public String getPhoto() {
        return Photo;
    }

    public void setPhoto(String photo) {
        Photo = photo;
    }

    public String getPhotoBase64() {
        return PhotoBase64;
    }

    public void setPhotoBase64(String photoBase64) {
        PhotoBase64 = photoBase64;
    }

    public String getDevAppKey() {
        return DevAppKey;
    }

    public void setDevAppKey(String devAppKey) {
        DevAppKey = devAppKey;
    }

    public String getDevAppSecret() {
        return DevAppSecret;
    }

    public void setDevAppSecret(String devAppSecret) {
        DevAppSecret = devAppSecret;
    }

    public int getTaxControlType() {
        return TaxControlType;
    }

    public void setTaxControlType(int taxControlType) {
        TaxControlType = taxControlType;
    }

    public String getTaxControlUrl() {
        return TaxControlUrl;
    }

    public void setTaxControlUrl(String taxControlUrl) {
        TaxControlUrl = taxControlUrl;
    }

    public String getKprName() {
        return KprName;
    }

    public void setKprName(String kprName) {
        KprName = kprName;
    }

    public String getSkrName() {
        return SkrName;
    }

    public void setSkrName(String skrName) {
        SkrName = skrName;
    }

    public String getFhrName() {
        return FhrName;
    }

    public void setFhrName(String fhrName) {
        FhrName = fhrName;
    }

    public String getInvoiceDeviceType() {
        return InvoiceDeviceType;
    }

    public void setInvoiceDeviceType(String invoiceDeviceType) {
        InvoiceDeviceType = invoiceDeviceType;
    }

    public String getInvoiceTypeCode() {
        return InvoiceTypeCode;
    }

    public void setInvoiceTypeCode(String invoiceTypeCode) {
        InvoiceTypeCode = invoiceTypeCode;
    }

    public String getPreferentialMark() {
        return PreferentialMark;
    }

    public void setPreferentialMark(String preferentialMark) {
        PreferentialMark = preferentialMark;
    }

    public String getTaxDiskNo() {
        return TaxDiskNo;
    }

    public void setTaxDiskNo(String taxDiskNo) {
        TaxDiskNo = taxDiskNo;
    }

    public String getInvoiceTerminalCode() {
        return InvoiceTerminalCode;
    }

    public void setInvoiceTerminalCode(String invoiceTerminalCode) {
        InvoiceTerminalCode = invoiceTerminalCode;
    }

    public String getOrgCode() {
        return OrgCode;
    }

    public void setOrgCode(String orgCode) {
        OrgCode = orgCode;
    }

    public List<Integer> getInvoicingTypes() {
        return InvoicingTypes;
    }

    public void setInvoicingTypes(List<Integer> invoicingTypes) {
        InvoicingTypes = invoicingTypes;
    }

    public String getBankName() {
        return BankName;
    }

    public void setBankName(String bankName) {
        BankName = bankName;
    }
}
