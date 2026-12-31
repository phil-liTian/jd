package com.jd.mallcoo.crm.mp.export;


import com.jd.mallcoo.crm.enums.PromotionTypeEnum;

import java.math.BigDecimal;

public class ConsumePromotionExport {
    /**
     * 优惠码
     */
    private String no;
    /**
     * 优惠规则码
     */
    private String ruleNo;
    /**
     * 优惠金额
     */
    private BigDecimal amount;
    /**
     * 优惠方式
     */
    private Integer promotionType;
    /**
     * 优惠方式文本
     */
    private String promotionTypeDesc;
    /**
     * 优惠说明
     */
    private String cpDesc;

    public ConsumePromotionExport(String no, String ruleNo, BigDecimal amount, Integer promotionType, String cpDesc) {
        this.no = no;
        this.ruleNo = ruleNo;
        this.amount = amount;
        this.promotionType = promotionType;
        this.cpDesc = cpDesc;
    }

    public String getNo() {
        return no;
    }

    public void setNo(String no) {
        this.no = no;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getPromotionType() {
        return promotionType;
    }

    public void setPromotionType(Integer promotionType) {
        this.promotionType = promotionType;
    }

    public String getCpDesc() {
        return cpDesc;
    }

    public void setCpDesc(String cpDesc) {
        this.cpDesc = cpDesc;
    }

    public String getPromotionTypeDesc() {
        return PromotionTypeEnum.getEnum(this.promotionType).getDesc();
    }
}
