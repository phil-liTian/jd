package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-11
 */
public class GreenIntegralChangeRecordDto {
    /**
     *记录ID
     */
    @ApiModelProperty(value = "记录ID",name = "Id")
    @JsonProperty("Id")
    private long id;
    /**
     * 积分类型
     * 1:消费
     */
    @ApiModelProperty(value = "积分类型(1：消费绿心，2：iTiandi积分兑换，3:公益捐赠)",name = "Type")
    @JsonProperty("Type")
    private Integer type;
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分",name = "Integral")
    @JsonProperty("Integral")
    private long integral;
    /**
     * 原因
     */
    @ApiModelProperty(value = "原因",name = "Reason")
    @JsonProperty("Reason")
    private String reason;
    /**
     *变更时间
     */
    @ApiModelProperty(value = "变更时间",name = "CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称",name = "MallName")
    @JsonProperty("MallName")
    private String mallName;
    //region 销售数据
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称",name = "ShopName")
    @JsonProperty(value = "ShopName")
    private String shopName;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty(value = "交易流水号（监听盒子生成的唯一的交易流水号）",name = "TradeSerialNo")
    @JsonProperty(value = "TradeSerialNo")
    private String tradeSerialNo;
    /**
     * 内部交易编号
     */
    @JsonProperty(value = "TradeID")
    @ApiModelProperty(value = "内部交易编号",name = "TradeID")
    private String tradeID ;
    /**
     * 交易单号
     */
    @ApiModelProperty(value = "交易单号",name = "TradeNo")
    @JsonProperty(value = "TradeNo")
    private String tradeNo;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额",name = "Amount")
    @JsonProperty(value = "Amount")
    private double amount;

    /**
     * 积分类型
     * 1:消费
     */
    @ApiModelProperty(value = "积分类型",name = "TypeName")
    @JsonProperty("TypeName")
    private String typeName;
    //endregion


    public String getTypeName() {
        return typeName;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
        switch (type)
        {
            case 1:
                this.typeName="消费绿心";
                break;
            case 2:
                this.typeName="iTiandi积分兑换";
                break;
            case 3:
                this.typeName="公益捐赠";
                break;
            case 4:
                this.typeName="任务奖励";
                break;
            default:
                this.typeName="";
                break;
        }
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
