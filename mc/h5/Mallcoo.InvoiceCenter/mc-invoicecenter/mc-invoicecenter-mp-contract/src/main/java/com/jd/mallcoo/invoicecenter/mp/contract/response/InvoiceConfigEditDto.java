package com.jd.mallcoo.invoicecenter.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.beans.factory.annotation.Value;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 15:18
 * @desc : 文件描述
 */
public class InvoiceConfigEditDto {
    /**
     * 商场ID
     */
    private Long mallid;

    /**
     * 主键
     */
    private Long id;

    /**
     * 开票业务
     */
    @JsonProperty("businessType")
    private int businessTypeInt;

    /**
     * 开票平台
     */
    @JsonProperty("platform")
    private int platformInt;

    /**
     * 账号
     */
    private String Account;

    /**
     * 密码
     */
    private String Secret;

    /**
     * 业务编号
     */
    private String BusinessNumber;

    /**
     * 盐值
     */
    private String SaltValue;

    /**
     * 平台编码
     */
    private String PlatformCode;

    /**
     * 开票企业信息
     */
    private TaxCompanyDto Company;

    /**
     * 不动产信息
     */
    private RealPropertyRentInfoDto realPropertyRentInfo;

    /**
     * 账号是否合法
     */
    private Boolean IsValidate;

    /**
     * 销方纳税人名称
     */
    private String SalesTaxName;

    /**
     * 销方纳税人识别号
     */
    private String SalesTaxNo;

    /**
     * 纳税人简称(企业简称)
     */
    private String SalesTaxShorter;

    /**
     * 电话
     */
    private String SalesTaxPhone;

    /**
     * 开票备注
     */
    private String InvoiceDesc;

    /**
     * 税收分类编码版本号
     */
    private String TaxVersion;


    /**
     * 邮箱
     */
    private boolean Email = true;

    /**
     * 短信
     */
    private boolean SMS;

    /**
     * 微信
     */
    private boolean WeChat;

    /**
     * 支付宝
     */
    private boolean Alipay;

    /**
     * 最大开票金额（元）
     */
    private double MaxInvoiceAmount;

    /**
     * 是否开启开票时间限制
     */
    private boolean IsTimeLimited = false;

    /**
     * 类型 1：仅开具交易时间{}天内的订单发票  2：仅开具上月{}号之后的订单发票
     */
    private Integer TimeLimitedType;

    /**
     * 仅开具上月{}号之后的订单发票
     */
    private Integer stimeLimitedValue = 1;

    /**
     * 具体值
     */
    private Integer TimeLimitedValue = 1;

    /**
     * 状态
     */
    private Integer status;

    /**
     * 开启备注
     */
    private boolean OpenRemark;

    /**
     * 备注
     */
    private String Remark;

    public Long getId() {
        return id;
    }

    public int getBusinessTypeInt() {
        return businessTypeInt;
    }

    public void setBusinessTypeInt(int businessTypeInt) {
        this.businessTypeInt = businessTypeInt;
    }

    public int getPlatformInt() {
        return platformInt;
    }

    public void setPlatformInt(int platformInt) {
        this.platformInt = platformInt;
    }

    public String getAccount() {
        return Account;
    }

    public void setAccount(String account) {
        Account = account;
    }

    public String getSecret() {
        return Secret;
    }

    public void setSecret(String secret) {
        Secret = secret;
    }

    public String getBusinessNumber() {
        return BusinessNumber;
    }

    public void setBusinessNumber(String businessNumber) {
        BusinessNumber = businessNumber;
    }

    public String getSaltValue() {
        return SaltValue;
    }

    public void setSaltValue(String saltValue) {
        SaltValue = saltValue;
    }

    public String getPlatformCode() {
        return PlatformCode;
    }

    public void setPlatformCode(String platformCode) {
        PlatformCode = platformCode;
    }

    public TaxCompanyDto getCompany() {
        return Company;
    }

    public void setCompany(TaxCompanyDto company) {
        Company = company;
    }

    public Boolean getValidate() {
        return IsValidate;
    }

    public void setValidate(Boolean validate) {
        IsValidate = validate;
    }

    public String getSalesTaxName() {
        return SalesTaxName;
    }

    public void setSalesTaxName(String salesTaxName) {
        SalesTaxName = salesTaxName;
    }

    public String getSalesTaxNo() {
        return SalesTaxNo;
    }

    public void setSalesTaxNo(String salesTaxNo) {
        SalesTaxNo = salesTaxNo;
    }

    public String getSalesTaxShorter() {
        return SalesTaxShorter;
    }

    public void setSalesTaxShorter(String salesTaxShorter) {
        SalesTaxShorter = salesTaxShorter;
    }

    public String getSalesTaxPhone() {
        return SalesTaxPhone;
    }

    public void setSalesTaxPhone(String salesTaxPhone) {
        SalesTaxPhone = salesTaxPhone;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getInvoiceDesc() {
        return InvoiceDesc;
    }

    public void setInvoiceDesc(String invoiceDesc) {
        InvoiceDesc = invoiceDesc;
    }

    public String getTaxVersion() {
        return TaxVersion;
    }

    public void setTaxVersion(String taxVersion) {
        TaxVersion = taxVersion;
    }

    public boolean isEmail() {
        return Email;
    }

    public void setEmail(boolean email) {
        Email = email;
    }

    public boolean isSMS() {
        return SMS;
    }

    public void setSMS(boolean SMS) {
        this.SMS = SMS;
    }

    public boolean isWeChat() {
        return WeChat;
    }

    public void setWeChat(boolean weChat) {
        WeChat = weChat;
    }

    public boolean isAlipay() {
        return Alipay;
    }

    public void setAlipay(boolean alipay) {
        Alipay = alipay;
    }

    public double getMaxInvoiceAmount() {
        return MaxInvoiceAmount;
    }

    public void setMaxInvoiceAmount(double maxInvoiceAmount) {
        MaxInvoiceAmount = maxInvoiceAmount;
    }

    public boolean isTimeLimited() {
        return IsTimeLimited;
    }

    public void setTimeLimited(boolean timeLimited) {
        IsTimeLimited = timeLimited;
    }

    public Integer getTimeLimitedType() {
        return TimeLimitedType;
    }

    public void setTimeLimitedType(Integer timeLimitedType) {
        TimeLimitedType = timeLimitedType;
    }

    public Integer getTimeLimitedValue() {
        return TimeLimitedValue;
    }

    public void setTimeLimitedValue(Integer timeLimitedValue) {
        TimeLimitedValue = timeLimitedValue;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public boolean isOpenRemark() {
        return OpenRemark;
    }

    public void setOpenRemark(boolean openRemark) {
        OpenRemark = openRemark;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    public RealPropertyRentInfoDto getRealPropertyRentInfo() {
        return realPropertyRentInfo;
    }

    public void setRealPropertyRentInfo(RealPropertyRentInfoDto realPropertyRentInfo) {
        this.realPropertyRentInfo = realPropertyRentInfo;
    }

    public Integer getStimeLimitedValue() {
        return stimeLimitedValue;
    }

    public void setStimeLimitedValue(Integer stimeLimitedValue) {
        this.stimeLimitedValue = stimeLimitedValue;
    }
}
