package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.aggregation.ArrayOperators;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public  class GetConsumeListRequest {
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", name = "mallId")
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", name = "userId")
    @JsonProperty("UserID")
    private long userId;
    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID", name = "shopId")
    @JsonProperty("ShopID")
    private long shopId;
    /**
     * 消费开始时间
     */
    @ApiModelProperty(value = "消费开始时间", name = "consumeStartTime")
    @JsonProperty("ConsumeStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime consumeStartTime;
    /**
     * 消费结束时间
     */
    @ApiModelProperty(value = "消费结束时间", name = "consumeEndTime")
    @JsonProperty("ConsumeEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime consumeEndTime;
    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty(value = "交易流水号（监听盒子生成的唯一的交易流水号）", name = "tradeSerialNo")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;
    /**
     * 创建开始时间
     */
    @ApiModelProperty(value = "创建开始时间", name = "createStartTime")
    @JsonProperty("CreateStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createStartTime;
    /**
     * 创建结束时间
     */
    @ApiModelProperty(value = "创建结束时间", name = "createEndTime")
    @JsonProperty("CreateEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createEndTime;
    /**
     * 消费积分来源
     */
    @ApiModelProperty(value = "消费积分来源", name = "consBonusOrigin")
    @JsonProperty("ConsBonusOrigin")
    private Integer consBonusOrigin;
    /**
     * 页码
     */
    @ApiModelProperty(value = "页码", name = "pageIndex")
    @JsonProperty("PageIndex")
    private int pageIndex;
    /**
     * 页数
     */
    @ApiModelProperty(value = "页数", name = "pageSize")
    @JsonProperty("PageSize")
    private int pageSize;

    /**
     * 0：正常积分
     */
    @ApiModelProperty(value = "0：正常积分", name = "bonusVerifyStatus")
    @JsonProperty("BonusVerifyStatus")
    private Integer bonusVerifyStatus;


    /**
     * 支付方式
     */
    @ApiModelProperty(value = "支付方式", name = "payType")
    @JsonProperty("PayType")
    private Integer payType;
    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public Integer getBonusVerifyStatus() {
        return bonusVerifyStatus;
    }

    public void setBonusVerifyStatus(Integer bonusVerifyStatus) {
        this.bonusVerifyStatus = bonusVerifyStatus;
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

    public LocalDateTime getConsumeStartTime() {
        return consumeStartTime;
    }

    public void setConsumeStartTime(LocalDateTime consumeStartTime) {
        this.consumeStartTime = consumeStartTime;
    }

    public LocalDateTime getConsumeEndTime() {
        return consumeEndTime;
    }

    public void setConsumeEndTime(LocalDateTime consumeEndTime) {
        this.consumeEndTime = consumeEndTime;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public LocalDateTime getCreateStartTime() {
        return createStartTime;
    }

    public void setCreateStartTime(LocalDateTime createStartTime) {
        this.createStartTime = createStartTime;
    }

    public LocalDateTime getCreateEndTime() {
        return createEndTime;
    }

    public void setCreateEndTime(LocalDateTime createEndTime) {
        this.createEndTime = createEndTime;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }
}
