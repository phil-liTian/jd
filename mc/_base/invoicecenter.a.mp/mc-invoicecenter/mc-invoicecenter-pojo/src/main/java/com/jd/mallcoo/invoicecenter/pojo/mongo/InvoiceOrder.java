package com.jd.mallcoo.invoicecenter.pojo.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.*;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.*;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import javax.print.DocFlavor;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:14
 * @desc : 发票订单
 */
@Document(collection = "InvoiceOrder")
public class InvoiceOrder extends AutoIncId {

    /**
     * 项目ID
     */
    @Field("MallID")
    private long MallID;

    /**
     * 用户ID
     */
    @Field("UID")
    private long UID;

    /**
     * 发票中心订单号
     */
    @Field("InvoiceOrderNo")
    private String InvoiceOrderNo;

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
     * 开票业务单号
     */
    @Field("BusinessOrderNo")
    private String BusinessOrderNo;


    /**
     * 合并开票的订单数
     */
    @Field("OrderNum")
    private int OrderNum;

    /**
     * 合计发票金额(分)
     */
    @Field("InvoiceAmount")
    private int InvoiceAmount;

    /**
     * 合并单据信息
     */
    @Field("OrderList")
    private List<BusinessOrder> OrderList;

    /**
     * 开票项目
     */
    @Field("ProjectList")
    private List<InvoiceProject> ProjectList;

    /**
     * 回调地址
     */
    @Field("ReturnUrl")
    private String ReturnUrl;

    /**
     * 发票类型
     */
    @Field("InvoiceType")
    private InvoiceTypeEnum InvoiceType;


    /**
     * 开票平台
     */
    @Field("Platform")
    private int Platform = 1;

    /**
     * 开票平台名称
     */
    @Field("PlatformName")
    private String PlatformName;

    /**
     * 购方纳税人信息
     */
    private TaxInfo Purchaser;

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
     * 开票状态
     */
    @Field("InvoiceStatus")
    private InvoiceStatusEnum InvoiceStatus;

    /**
     * 开票ID(开票平台返回)
     */
    @Field("InvoiceID")
    private String InvoiceID;

    /**
     * 发票详情
     */
    @Field("InvoiceDetail")
    private InvoiceDetailModel InvoiceDetail;

    /// <summary>
    /// 微信插卡状态
    /// </summary>
    @Field("WxCardStatus")
    private WeChatCardStatusEnum WxCardStatus;

    /// <summary>
    /// 微信插卡详情
    /// </summary>
    @Field("WxCardDetail")
    private WeChatCardDetail WxCardDetail;

    /// <summary>
    /// 邮件发送状态
    /// </summary>
    @Field("EmailStatus")
    private EmailStatusEnum EmailStatus;

    /// <summary>
    /// 邮箱
    /// </summary>
    @Field("Email")
    private String Email;

    /**
     * 短信发送状态
     */
    @Field("SMSStatus")
    private SMSStatusEnum SMSStatus;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String Mobile;

    /**
     * 发票地址
     */
    @Field("InvoiceUrl")
    private String InvoiceUrl;

    /**
     * 发票地址
     */
    @Field("HasInvoiceUrl")
    private boolean HasInvoiceUrl = false;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime CreateTime = LocalDateTime.now();

    /**
     * 过期时间
     */
    @Field("ExpireTime")
    private LocalDateTime ExpireTime;

    /**
     * 开票时间
     */
    @Field("InvoiceTime")
    private LocalDateTime InvoiceTime;

    /**
     * 订单时间
     */
    @Field("OrderTime")
    private LocalDateTime OrderTime = LocalDateTime.now();

    /**
     * 订单时间
     */
    @Field("OrderEndTime")
    private LocalDateTime OrderEndTime = LocalDateTime.now();

    /**
     * 业务编号
     */
    @Field("BusinessNumber")
    private String BusinessNumber;

    /**
     * RefId
     */
    @Field("RefId")
    private String RefId;

    /**
     * 支付宝插卡状态
     */
    @Field("AliCardStatus")
    private AliCardStatusEnum AliCardStatus = AliCardStatusEnum.UnAuth;

    /**
     * 微信插卡状态
     */
    @Field("AliCardDetail")
    private AliCardDetailModel AliCardDetail = new AliCardDetailModel();

    /**
     * 重试次数
     */
    @Field("RetryCount")
    private int RetryCount = 0;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long ShopID;

    /**
     * 开票用户类型
     */
    @Field("UserType")
    private UserTypeEnum UserType = UserTypeEnum.CUser;

    /**
     * 默认电子普票
     */
    @Field("InvoicingType")
    private InvoicingTypeEnum InvoicingType = InvoicingTypeEnum.VATEI;

    /**
     * 最后一次更新（add 2024年9月29日13:46:02）
     */
    @Field("LastUpdateTime")
    private LocalDateTime LastUpdateTime = LocalDateTime.now();

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public String getInvoiceOrderNo() {
        return InvoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        InvoiceOrderNo = invoiceOrderNo;
    }

    public String getBusinessOrderNo() {
        return BusinessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        BusinessOrderNo = businessOrderNo;
    }

    public int getOrderNum() {
        return OrderNum;
    }

    public void setOrderNum(int orderNum) {
        OrderNum = orderNum;
    }

    public int getInvoiceAmount() {
        return InvoiceAmount;
    }

    public void setInvoiceAmount(int invoiceAmount) {
        InvoiceAmount = invoiceAmount;
    }

    public List<BusinessOrder> getOrderList() {
        return OrderList;
    }

    public void setOrderList(List<BusinessOrder> orderList) {
        OrderList = orderList;
    }

    public List<InvoiceProject> getProjectList() {
        return ProjectList;
    }

    public void setProjectList(List<InvoiceProject> projectList) {
        ProjectList = projectList;
    }

    public String getReturnUrl() {
        return ReturnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        ReturnUrl = returnUrl;
    }

    public InvoiceTypeEnum getInvoiceType() {
        return InvoiceType;
    }

    public void setInvoiceType(InvoiceTypeEnum invoiceType) {
        InvoiceType = invoiceType;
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

    public TaxInfo getPurchaser() {
        return Purchaser;
    }

    public void setPurchaser(TaxInfo purchaser) {
        Purchaser = purchaser;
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

    public InvoiceStatusEnum getInvoiceStatus() {
        return InvoiceStatus;
    }

    public void setInvoiceStatus(InvoiceStatusEnum invoiceStatus) {
        InvoiceStatus = invoiceStatus;
    }

    public String getInvoiceID() {
        return InvoiceID;
    }

    public void setInvoiceID(String invoiceID) {
        InvoiceID = invoiceID;
    }

    public InvoiceDetailModel getInvoiceDetail() {
        return InvoiceDetail;
    }

    public void setInvoiceDetail(InvoiceDetailModel invoiceDetail) {
        InvoiceDetail = invoiceDetail;
    }

    public WeChatCardStatusEnum getWxCardStatus() {
        return WxCardStatus;
    }

    public void setWxCardStatus(WeChatCardStatusEnum wxCardStatus) {
        WxCardStatus = wxCardStatus;
    }

    public WeChatCardDetail getWxCardDetail() {
        return WxCardDetail;
    }

    public void setWxCardDetail(WeChatCardDetail wxCardDetail) {
        WxCardDetail = wxCardDetail;
    }

    public EmailStatusEnum getEmailStatus() {
        return EmailStatus;
    }

    public void setEmailStatus(EmailStatusEnum emailStatus) {
        EmailStatus = emailStatus;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }

    public SMSStatusEnum getSMSStatus() {
        return SMSStatus;
    }

    public void setSMSStatus(SMSStatusEnum SMSStatus) {
        this.SMSStatus = SMSStatus;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getInvoiceUrl() {
        return InvoiceUrl;
    }

    public void setInvoiceUrl(String invoiceUrl) {
        InvoiceUrl = invoiceUrl;
    }

    public boolean isHasInvoiceUrl() {
        return HasInvoiceUrl;
    }

    public void setHasInvoiceUrl(boolean hasInvoiceUrl) {
        HasInvoiceUrl = hasInvoiceUrl;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        CreateTime = createTime;
    }

    public LocalDateTime getExpireTime() {
        return ExpireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        ExpireTime = expireTime;
    }

    public LocalDateTime getInvoiceTime() {
        return InvoiceTime;
    }

    public void setInvoiceTime(LocalDateTime invoiceTime) {
        InvoiceTime = invoiceTime;
    }

    public LocalDateTime getOrderTime() {
        return OrderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        OrderTime = orderTime;
    }

    public LocalDateTime getOrderEndTime() {
        return OrderEndTime;
    }

    public void setOrderEndTime(LocalDateTime orderEndTime) {
        OrderEndTime = orderEndTime;
    }

    public String getBusinessNumber() {
        return BusinessNumber;
    }

    public void setBusinessNumber(String businessNumber) {
        BusinessNumber = businessNumber;
    }

    public String getRefId() {
        return RefId;
    }

    public void setRefId(String refId) {
        RefId = refId;
    }

    public AliCardStatusEnum getAliCardStatus() {
        return AliCardStatus;
    }

    public void setAliCardStatus(AliCardStatusEnum aliCardStatus) {
        AliCardStatus = aliCardStatus;
    }

    public AliCardDetailModel getAliCardDetail() {
        return AliCardDetail;
    }

    public void setAliCardDetail(AliCardDetailModel aliCardDetail) {
        AliCardDetail = aliCardDetail;
    }

    public int getRetryCount() {
        return RetryCount;
    }

    public void setRetryCount(int retryCount) {
        RetryCount = retryCount;
    }

    public Long getShopID() {
        return ShopID;
    }

    public void setShopID(Long shopID) {
        ShopID = shopID;
    }

    public UserTypeEnum getUserType() {
        return UserType;
    }

    public void setUserType(UserTypeEnum userType) {
        UserType = userType;
    }

    public InvoicingTypeEnum getInvoicingType() {
        return InvoicingType;
    }

    public void setInvoicingType(InvoicingTypeEnum invoicingType) {
        InvoicingType = invoicingType;
    }

    public LocalDateTime getLastUpdateTime() {
        return LastUpdateTime;
    }

    public void setLastUpdateTime(LocalDateTime lastUpdateTime) {
        LastUpdateTime = lastUpdateTime;
    }
}
