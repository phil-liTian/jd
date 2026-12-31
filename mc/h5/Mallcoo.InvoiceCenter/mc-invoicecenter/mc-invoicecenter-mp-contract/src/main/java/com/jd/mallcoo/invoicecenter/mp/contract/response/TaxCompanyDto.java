package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 15:22
 * @desc : 文件描述
 */
public class TaxCompanyDto {

    /**
     * 法人名称
     */
    private String LegalName;

    /**
     * 地区编码
     */
    private String RegionCode;

    /**
     * 城市名称
     */
    private String CityName;

    /**
     * 联系人/开票人
     */
    private String LinkMan;

    /**
     * 联系邮箱
     */
    private String LinkEmail;

    /**
     * 联系电话
     */
    private String LinkMobile;

    /**
     * 企业经营地址
     */

    private String Address;

    /**
     * 银行账号
     */
    private String BankNo;

    /**
     * 银行
     */
    private String BankName;

    /**
     * 设别编号(税空盒子专用)
     */
    private String DeviceNo;

    /**
     * 照片
     */
    private String Photo;

    /**
     * 开发者AppKey
     */
    private String DevAppKey;

    /**
     * 开发者AppSecret
     */
    private String DevAppSecret;

    /**
     * 税控
     */
    private int TaxControlType;

    /**
     * 税控url
     */
    private String TaxControlUrl;

    /**
     * 开票人姓名
     */
    private String KprName;

    /**
     * 收款人姓名
     */
    private String SkrName;

    /**
     * 复核人姓名
     */
    private String FhrName;
    /**
     * 设备类型
     */
    private String InvoiceDeviceType;
    /**
     * 发票种类编码
     */
    private String InvoiceTypeCode;
    /**
     * 是否使用优惠政策
     */
    private String PreferentialMark;
    /**
     * 税控盘编号
     */
    private String TaxDiskNo;
    /**
     * 开票点编码
     */
    private String InvoiceTerminalCode;
    /**
     * 组织机构编码
     */
    private String OrgCode;

    /**
     * 辅助字段
     */
    private String PhotoBase64;

    /**
     * 支持开票类型
     */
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

    public String getPhotoBase64() {
        return PhotoBase64;
    }

    public void setPhotoBase64(String photoBase64) {
        PhotoBase64 = photoBase64;
    }

    public String getBankName() {
        return BankName;
    }

    public void setBankName(String bankName) {
        BankName = bankName;
    }

    public List<Integer> getInvoicingTypes() {
        return InvoicingTypes;
    }

    public void setInvoicingTypes(List<Integer> invoicingTypes) {
        InvoicingTypes = invoicingTypes;
    }
}
