package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 积分发放请求
 */
public class BonusPostRequest {

    @Schema(description = "应用渠道ID")
    @JsonProperty("AppChannelID")
    private String appChannelId;

    @Schema(description = "应用渠道名称")
    @JsonProperty("AppChannelName")
    private String appChannelName;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID")
    @JsonProperty("UserID")
    private long userId;

    @Schema(description = "商户ID")
    @JsonProperty("ShopID")
    private long shopId;

    @Schema(description = "第三方商户编号")
    @JsonProperty("ShopCode")
    private String shopCode;

    @Schema(description = "设备编号")
    @JsonProperty("DeviceID")
    private String deviceId;

    @Schema(description = "积分")
    @JsonProperty("Bonus")
    private double bonus;

    @Schema(description = "消费金额")
    @JsonProperty("Cost")
    private double cost;

    @Schema(description = "消费流水号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    @Schema(description = "关联唯一单号")
    @JsonProperty("RefID")
    private String refId;

    @Schema(description = "积分动作")
    @JsonProperty("BonusAction")
    private Integer bonusAction;

    @Schema(description = "积分渠道(相应的动作的渠道枚举值)")
    @JsonProperty("BonusChannel")
    private int bonusChannel;

    @Schema(description = "积分渠道名称")
    @JsonProperty("BonusChannelName")
    private String bonusChannelName;

    @Schema(description = "积分原因")
    @JsonProperty("Reason")
    private String reason;

    @Schema(description = "预留拓展字段")
    @JsonProperty("Other")
    private String other;

    @Schema(description = "第三方积分接口操作密码")
    @JsonProperty("Pwd")
    private String pwd;

    @Schema(description = "积分操作时间")
    @JsonProperty("BonusTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bonusTime;

    @Schema(description = "记录创建人ID")
    @JsonProperty("CreatorID")
    private long creatorId;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "是否只计算")
    @JsonProperty("isOnlyCheck")
    private boolean isOnlyCheck;

    @Schema(description = "订单单号")
    @JsonProperty("Remark1")
    private String remark1;

    @Schema(description = "商户名称")
    @JsonProperty("Remark2")
    private String remark2;

    @Schema(description = "消费金额")
    @JsonProperty("Remark3")
    private String remark3;

    @Schema(description = "消费时间")
    @JsonProperty("Remark4")
    private String remark4;

    @Schema(description = "支付方式")
    @JsonProperty("PayType")
    private Integer payType;

    @Schema(description = "业务来源ID{开放平台：1}")
    @JsonProperty("BusinessSourceID")
    private int businessSourceId;

    @Schema(description = "业务来源自定义数据")
    @JsonProperty("BusinessSourceData")
    private String businessSourceData;

    @Schema(description = "是否异步同步会员")
    @JsonProperty("IsAsynchronous")
    private boolean isAsynchronous;

    @Schema(description = "积分清零时间")
    @JsonProperty("BonusClearTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bonusClearTime;

    public String getSearchKey() {
        return String.format("mid:%d", mallId);
    }

    public String getAppChannelId() {
        return appChannelId;
    }

    public void setAppChannelId(String appChannelId) {
        this.appChannelId = appChannelId;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public double getCost() {
        return cost;
    }

    public void setCost(double cost) {
        this.cost = cost;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public int getBonusChannel() {
        return bonusChannel;
    }

    public void setBonusChannel(int bonusChannel) {
        this.bonusChannel = bonusChannel;
    }

    public String getBonusChannelName() {
        return bonusChannelName;
    }

    public void setBonusChannelName(String bonusChannelName) {
        this.bonusChannelName = bonusChannelName;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getPwd() {
        return pwd;
    }

    public void setPwd(String pwd) {
        this.pwd = pwd;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public boolean getIsOnlyCheck() {
        return isOnlyCheck;
    }

    public void setIsOnlyCheck(boolean isOnlyCheck) {
        this.isOnlyCheck = isOnlyCheck;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public int getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(int businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public boolean getIsAsynchronous() {
        return isAsynchronous;
    }

    public void setIsAsynchronous(boolean isAsynchronous) {
        this.isAsynchronous = isAsynchronous;
    }

    public LocalDateTime getBonusClearTime() {
        return bonusClearTime;
    }

    public void setBonusClearTime(LocalDateTime bonusClearTime) {
        this.bonusClearTime = bonusClearTime;
    }
}