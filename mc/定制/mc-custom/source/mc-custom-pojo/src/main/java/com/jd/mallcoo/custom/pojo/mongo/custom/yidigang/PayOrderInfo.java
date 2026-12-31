package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.common.utils.otm.ObjToMapAnnotation;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 缴费订单信息
 */
@Document(collection = "PayOrderInfo")
public class PayOrderInfo extends BaseMallIdEntity {

    /**
     * 订单编号
     */
    @ObjToMapAnnotation(key = "OrderNum")
    @Field(value = "OrderNum")
    private String orderNum;
    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */
    @Field(value = "Unit")
    private Integer unit;

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 会员卡号
     */
    @Field(value = "MemberCard")
    private String memberCard;

    /**
     * 手机号
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 车牌号1
     */
    @Field(value = "CarNumOne")
    private String carNumOne;

    /**
     * 车牌号2
     */
    @Field(value = "CarNumTwo")
    private String carNumTwo;

    /**
     * 价格类型 枚举：CarUserEnum
     */
    @Field(value = "PriceType")
    private Long priceType;

    @Field(value = "Price")
    private BigDecimal price;

    /**
     * 时长
     */
    @Field(value = "Duration")
    private Long duration;

    /**
     * 订单总金额
     */
    @Field(value = "TotalAmount")
    private BigDecimal totalAmount;

    /**
     * 生效时间
     */
    @Field(value = "EffectTime")
    private LocalDateTime effectTime;

    /**
     * 失效时间
     */
    @ObjToMapAnnotation(key = "InvalidTime")
    @Field(value = "InvalidTime")
    private LocalDateTime invalidTime;

    /**
     * 车牌更新时间
     */
    @Field(value = "CarNumChangeTime")
    private LocalDateTime carNumChangeTime;

    /**
     * 支付订单id
     */
    @Field(value = "PayOrderID")
    private String payOrderID;
    /**
     * 支付状态 枚举：PayStatusEnum
     */
    @Field(value = "PayStatus")
    private Integer payStatus;

    /**
     * 支付平台交易号
     */
    @Field(value = "PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /**
     * 退款单号
     */
    @Field(value = "returnTradeNo")
    private String returnTradeNo;

    /**
     * 支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 支付方式
     */
    @Field(value = "PayType")
    private Integer payType;
    /**
     * 异常原因
     */
    @Field(value = "ErrorMsg")
    private String errorMsg;

    @Field(value = "InvoiceNo")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @Field(value = "InvaiceStatus")
    private Integer invaiceStatus;

    /**
     * 停简单长租卡id
     */
    @Field(value = "TJD_CardId")
    private String tJD_cardId;
    @Field(value = "UsergroupId")
    private String usergroupId;

    /**
     * 协议管理
     */
    @Field(value = "AgreementManager")
    private String agreementManager;

    @Field(value = "BuildName")
    private String buildName;

    @Field(value = "BuildId")
    private Integer buildId;
    /**
     * 公司
     */
    @Field(value = "Company")
    private String company;

    public String getReturnTradeNo() {
        return returnTradeNo;
    }

    public void setReturnTradeNo(String returnTradeNo) {
        this.returnTradeNo = returnTradeNo;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public Integer getBuildId() {
        return buildId;
    }

    public void setBuildId(Integer buildId) {
        this.buildId = buildId;
    }

    public String getBuildName() {
        return buildName;
    }

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public String getUsergroupId() {
        return usergroupId;
    }

    public void setUsergroupId(String usergroupId) {
        this.usergroupId = usergroupId;
    }

    public String getAgreementManager() {
        return agreementManager;
    }

    public void setAgreementManager(String agreementManager) {
        this.agreementManager = agreementManager;
    }

    @ObjToMapAnnotation(key = "CardNo")
    public String CardNo() {
        List<String> cars = new ArrayList<>();
        cars.add(carNumOne);
        cars.add(carNumTwo);
        cars = cars.stream().filter(x -> !x.isBlank()).collect(Collectors.toList());
        return String.join("、", cars);
    }

    public Integer getUnit() {
        return unit;
    }

    public void setUnit(Integer unit) {
        this.unit = unit;
    }

    public String gettJD_cardId() {
        return tJD_cardId;
    }

    public void settJD_cardId(String tJD_cardId) {
        this.tJD_cardId = tJD_cardId;
    }

    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvaiceStatus() {
        return invaiceStatus;
    }

    public void setInvaiceStatus(Integer invaiceStatus) {
        this.invaiceStatus = invaiceStatus;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMemberCard() {
        return memberCard;
    }

    public void setMemberCard(String memberCard) {
        this.memberCard = memberCard;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getCarNumOne() {
        return carNumOne;
    }

    public void setCarNumOne(String carNumOne) {
        this.carNumOne = carNumOne;
    }

    public String getCarNumTwo() {
        return carNumTwo;
    }

    public void setCarNumTwo(String carNumTwo) {
        this.carNumTwo = carNumTwo;
    }

    public Long getPriceType() {
        return priceType;
    }

    public void setPriceType(Long priceType) {
        this.priceType = priceType;
    }

    public Long getDuration() {
        return duration;
    }

    public void setDuration(Long duration) {
        this.duration = duration;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public LocalDateTime getEffectTime() {
        return effectTime;
    }

    public void setEffectTime(LocalDateTime effectTime) {
        this.effectTime = effectTime;
    }

    public LocalDateTime getInvalidTime() {
        return invalidTime;
    }

    public void setInvalidTime(LocalDateTime invalidTime) {
        this.invalidTime = invalidTime;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public LocalDateTime getCarNumChangeTime() {
        return carNumChangeTime;
    }

    public void setCarNumChangeTime(LocalDateTime carNumChangeTime) {
        this.carNumChangeTime = carNumChangeTime;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public String getErrorMsg() {
        return errorMsg;
    }

    public void setErrorMsg(String errorMsg) {
        this.errorMsg = errorMsg;
    }

}
