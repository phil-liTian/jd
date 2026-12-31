package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public class ConsumePromotionCModel {
    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo ;
    /**
     * 交易单号
     */
    @JsonProperty("TradeNO")
    private String tradeNo ;
    /**
     * 优惠类型
     */
    @JsonProperty("PromotionType")
    private Integer promotionType ;
    /**
     * 优惠规则编码
     */
    @JsonProperty("RuleNo")
    private String ruleNo ;
    /**
     * 优惠码
     */
    @JsonProperty("No")
    private String no ;
    /**
     * 优惠说明
     */
    @JsonProperty("Desc")
    private String desc ;
    /**
     * 优惠金额
     */
    @JsonProperty("Amount")
    private double amount ;

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public Integer getPromotionType() {
        return promotionType;
    }

    public void setPromotionType(Integer promotionType) {
        this.promotionType = promotionType;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getNo() {
        return no;
    }

    public void setNo(String no) {
        this.no = no;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }
}
