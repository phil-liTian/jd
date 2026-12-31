package com.jd.mallcoo.crm.contract.request.consume;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class ConsumePromotionCModel {
    /// <summary>
    /// 优惠类型
    /// </summary>
    @ApiModelProperty(value = "优惠类型")
    private Integer promotionType ;
    /// <summary>
    /// 优惠规则编码
    /// </summary>
    @ApiModelProperty(value = "优惠规则编码")
    private String ruleNo ;
    /// <summary>
    /// 优惠码
    /// </summary>
    @ApiModelProperty(value = "优惠码")
    private String no ;
    /// <summary>
    /// 优惠说明
    /// </summary>
    @ApiModelProperty(value = "优惠说明")
    private String desc ;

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

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    /// <summary>
    /// 优惠金额
    /// </summary>
    @ApiModelProperty(value = "优惠金额")
    private BigDecimal amount ;
}
