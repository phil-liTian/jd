package com.jd.mallcoo.crm.mp.domain;


import java.math.BigDecimal;

public class ConsumePromotionExportWrapper {
    /**
     * 交易id
     */
    private String tradeId;
    /**
     * 项目id
     */
    private Long projectId;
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
     * 优惠金额
     */
    private Integer promotionType;
    /**
     * 优惠说明
     */
    private String cpDesc;

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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
}
