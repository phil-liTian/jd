package com.jd.mallcoo.invoicecenter.pojo.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.GoodsConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.RealPropertyRentInfo;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.TaxCompany;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Document(collection = "InvoiceConfig")
public class InvoiceConfig extends BaseEntity {

    /**
     * 商场ID
     */
    @Field("MallID")
    private long MallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String MallName;

    /**
     * 开票业务
     */
    @Field("BusinessType")
    private int BusinessType;

    /**
     * 开票业务名称
     */
    @Field("BusinessTypeName")
    private String BusinessTypeName;

    /**
     * 开票平台
     */
    @Field("Platform")
    private int Platform;

    /**
     * 开票平台
     */
    @Field("PlatformName")
    private String PlatformName;

    /**
     * 账号
     */
    @Field("Account")
    private String Account;

    /**
     * 密码
     */
    @Field("Secret")
    private String Secret;

    /**
     * 盐值
     */
    @Field("SaltValue")
    private String SaltValue;

    /**
     * 平台编码
     */
    @Field("PlatformCode")
    private String PlatformCode;

    /**
     * 开票企业信息
     */
    @Field("Company")
    private TaxCompany Company;

    /**
     * 不动产信息
     */
    @Field("RealPropertyRentInfo")
    private RealPropertyRentInfo RealPropertyRentInfo;

    /**
     * 账号是否合法
     */
    @Field("IsValidate")
    private Boolean IsValidate;

    /**
     * 不合法原因
     */
    @Field("Reason")
    private String Reason;

    /**
     * 销方纳税人名称
     */
    @Field("SalesTaxName")
    private String SalesTaxName;

    /**
     * 销方纳税人识别号
     */
    @Field("SalesTaxNo")
    private String SalesTaxNo;

    /**
     * 纳税人简称(企业简称)
     */
    @Field("SalesTaxShorter")
    private String SalesTaxShorter;

    /**
     * 电话
     */
    @Field("SalesTaxPhone")
    private String SalesTaxPhone;

    /**
     * 最大开票金额（元）
     */
    @Field("MaxInvoiceAmount")
    private double MaxInvoiceAmount;

    /**
     * 微信开票平台配置
     */
    @Field("WxInvoiceConfig")
    private WxInvoiceConfig WxInvoiceConfig;

    /**
     * 是否开启开票时间限制
     */
    @Field("IsTimeLimited")
    private boolean IsTimeLimited;

    /**
     * 类型 1：仅开具交易时间{}天内的订单发票  2：仅开具上月{}号之后的订单发票
     */
    @Field("TimeLimitedType")
    private Integer TimeLimitedType;

    /**
     * 具体值
     */
    @Field("TimeLimitedValue")
    private Integer TimeLimitedValue;

    /**
     * 业务编号
     */
    @Field("BusinessNumber")
    private String BusinessNumber;

    /**
     * 开票备注
     */
    @Field("InvoiceDesc")
    private String InvoiceDesc;

    /**
     * 开启备注
     */
    @Field("OpenRemark")
    private boolean OpenRemark;

    /**
     * 备注
     */
    @Field("Remark")
    private String Remark;

    /**
     * 税收分类编码版本号
     */
    @Field("TaxVersion")
    private String TaxVersion;

    /**
     * 邮箱
     */
    @Field("Email")
    private boolean Email;

    /**
     * 短信
     */
    @Field("SMS")
    private boolean SMS;

    /**
     * 微信
     */
    @Field("WeChat")
    private boolean WeChat;

    /**
     * 支付宝
     */
    @Field("Alipay")
    private boolean Alipay;

    /**
     * 开票商品配置
     */
    private GoodsConfig goodsConfig;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public int getBusinessType() {
        return BusinessType;
    }

    public void setBusinessType(int businessType) {
        BusinessType = businessType;
    }

    public String getBusinessTypeName() {
        return BusinessTypeName;
    }

    public void setBusinessTypeName(String businessTypeName) {
        BusinessTypeName = businessTypeName;
    }

    public int getPlatform() {
        return Platform;
    }

    public void setPlatform(int platform) {
        Platform = platform;
    }

    public String getPlatformName() {
        return PlatformName;
    }

    public void setPlatformName(String platformName) {
        PlatformName = platformName;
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

    public TaxCompany getCompany() {
        return Company;
    }

    public void setCompany(TaxCompany company) {
        Company = company;
    }

    public Boolean getValidate() {
        return IsValidate;
    }

    public void setValidate(Boolean validate) {
        IsValidate = validate;
    }

    public String getReason() {
        return Reason;
    }

    public void setReason(String reason) {
        Reason = reason;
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

    public double getMaxInvoiceAmount() {
        return MaxInvoiceAmount;
    }

    public void setMaxInvoiceAmount(double maxInvoiceAmount) {
        MaxInvoiceAmount = maxInvoiceAmount;
    }

    public com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig getWxInvoiceConfig() {
        return WxInvoiceConfig;
    }

    public void setWxInvoiceConfig(com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig wxInvoiceConfig) {
        WxInvoiceConfig = wxInvoiceConfig;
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

    public String getBusinessNumber() {
        return BusinessNumber;
    }

    public void setBusinessNumber(String businessNumber) {
        BusinessNumber = businessNumber;
    }

    public String getInvoiceDesc() {
        return InvoiceDesc;
    }

    public void setInvoiceDesc(String invoiceDesc) {
        InvoiceDesc = invoiceDesc;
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

    public RealPropertyRentInfo getRealPropertyRentInfo() {
        return RealPropertyRentInfo;
    }

    public void setRealPropertyRentInfo(RealPropertyRentInfo realPropertyRentInfo) {
        RealPropertyRentInfo = realPropertyRentInfo;
    }

    public GoodsConfig getGoodsConfig() {
        return goodsConfig;
    }

    public void setGoodsConfig(GoodsConfig goodsConfig) {
        this.goodsConfig = goodsConfig;
    }
}
