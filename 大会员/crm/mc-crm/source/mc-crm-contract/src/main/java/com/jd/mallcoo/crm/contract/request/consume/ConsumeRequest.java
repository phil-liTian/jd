package com.jd.mallcoo.crm.contract.request.consume;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@ApiModel(value = "消费")
public class ConsumeRequest {
    /// <summary>
    /// 业务关联单号
    /// </summary>

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public String getExpand() {
        return expand;
    }

    public void setExpand(String expand) {
        this.expand = expand;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNO() {
        return tradeNO;
    }

    public void setTradeNO(String tradeNO) {
        this.tradeNO = tradeNO;
    }

    public String getDeviceID() {
        return deviceID;
    }

    public void setDeviceID(String deviceID) {
        this.deviceID = deviceID;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public boolean isComplate() {
        return isComplate;
    }

    public void setComplate(boolean complate) {
        isComplate = complate;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public long getOpreateUserID() {
        return opreateUserID;
    }

    public void setOpreateUserID(Long opreateUserID) {
        this.opreateUserID = opreateUserID;
    }

    public String getOpreateUserName() {
        return opreateUserName;
    }

    public void setOpreateUserName(String opreateUserName) {
        this.opreateUserName = opreateUserName;
    }

    public List<ConsumeSkuCModel> getConsumeSku() {
        return consumeSku;
    }

    public void setConsumeSku(List<ConsumeSkuCModel> consumeSku) {
        this.consumeSku = consumeSku;
    }

    public List<ConsumePromotionCModel> getConsumePromotion() {
        return consumePromotion;
    }

    public void setConsumePromotion(List<ConsumePromotionCModel> consumePromotion) {
        this.consumePromotion = consumePromotion;
    }

    public List<ConsumePayCModel> getConsumePay() {
        return consumePay;
    }

    public void setConsumePay(List<ConsumePayCModel> consumePay) {
        this.consumePay = consumePay;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public BigDecimal getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(BigDecimal promotionAmount) {
        this.promotionAmount = promotionAmount;
    }

    public List<ExternalSystemDetail> getExternalSystemDetailList() {
        return externalSystemDetailList;
    }

    public void setExternalSystemDetailList(List<ExternalSystemDetail> externalSystemDetailList) {
        this.externalSystemDetailList = externalSystemDetailList;
    }

    public String getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(String businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public String getAppChannelID() {
        return appChannelID;
    }

    public void setAppChannelID(String appChannelID) {
        this.appChannelID = appChannelID;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public LocalDateTime getSubmitTime() {
        return submitTime;
    }

    public void setSubmitTime(LocalDateTime submitTime) {
        this.submitTime = submitTime;
    }

    @ApiModelProperty(value = "业务关联单号")
    private String refID;

    @ApiModelProperty(value = "应用一级渠道")
    private String channel1;

    @ApiModelProperty(value = "应用二级渠道")
    private String channel2;

    @ApiModelProperty(value = "应用三级渠道")
    private String channel3;

    @ApiModelProperty(value = "拓展渠道")
    private String expand;

    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty(value = "用户外部编号")
    private String userRefId;

    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    @ApiModelProperty(value = "第三方商户编号")
    private String shopCode;

    @ApiModelProperty(value = "交易金额")
    private BigDecimal amount;

    @ApiModelProperty(value = "消费积分来源")
    private Integer consBonusOrigin;

    @ApiModelProperty(value = "交易流水号")
    private String tradeSerialNo;

    @ApiModelProperty(value = "交易单号")
    private String tradeNO;

    @ApiModelProperty(value = "设备ID")
    private String deviceID;

    @ApiModelProperty(value = "交易时间")
    private LocalDateTime tradeTime;

    @ApiModelProperty(value = "用户提交时间, 传值时用于与交易时间确认消费间隔，从而判断是否可以积分")
    private LocalDateTime submitTime;

    @ApiModelProperty(value = "是否整单")
    private boolean isComplate;

    @ApiModelProperty(value = "描述")
    private String desc;

    @ApiModelProperty(value = "预留拓展字段")
    private String other;

    @ApiModelProperty(value = "操作人ID")
    private long opreateUserID;

    @ApiModelProperty(value = "操作人UserName")
    private String opreateUserName;

    @ApiModelProperty(value = "消费商品信息")
    private List<ConsumeSkuCModel> consumeSku;

    @ApiModelProperty(value = "订单优惠")
    private List<ConsumePromotionCModel> consumePromotion;

    @ApiModelProperty(value = "支付明细")
    private List<ConsumePayCModel> consumePay;

    @ApiModelProperty(value = "订单总金额=应付金额+优惠金额")
    private BigDecimal totalAmount;

    @ApiModelProperty(value = "优惠金额")
    private BigDecimal promotionAmount;

    @ApiModelProperty(value = "其它条件集合")
    private List<ExternalSystemDetail> externalSystemDetailList;

    @ApiModelProperty(value = "业务来源ID")
    private String businessSourceID;

    @ApiModelProperty(value = "业务来源自定义数据")
    private String businessSourceData;

    @ApiModelProperty(value = "应用渠道ID")
    private String appChannelID;

    @ApiModelProperty(value = "应用渠道名称")
    private String appChannelName;

    @ApiModelProperty(value = "消费小票图片集合")
    private List<String> consumePhotoList;
}
