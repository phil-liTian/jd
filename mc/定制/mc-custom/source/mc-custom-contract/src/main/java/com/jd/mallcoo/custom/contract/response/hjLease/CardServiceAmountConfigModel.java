package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class CardServiceAmountConfigModel {

//    /**
//     * 是否允许会员 抵扣
//     */
//    @ApiModelProperty(value = "是否允许会员 抵扣")
//    private boolean allowMemberDeduction;

    /**
     * 会员卡 主键
     */
    @ApiModelProperty(value = "会员卡 主键")
    private Long cardTypeID;

    /**
     * 会员卡名称
     */
    @ApiModelProperty(value = "会员卡名称")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @ApiModelProperty(value = "会员卡等级")
    private Integer cardLevel;

    /**
     * 当前卡级 服务费抵扣金额
     */
    @ApiModelProperty(value = "服务费抵扣金额")
    private BigDecimal amount;

    /**
     * 当前卡级 服务费抵扣 时长
     */
    @ApiModelProperty(value = "服务费抵扣 时长")
    private Integer timeMinute;


//    public boolean isAllowMemberDeduction() {
//        return allowMemberDeduction;
//    }
//
//    public void setAllowMemberDeduction(boolean allowMemberDeduction) {
//        this.allowMemberDeduction = allowMemberDeduction;
//    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getTimeMinute() {
        return timeMinute;
    }

    public void setTimeMinute(Integer timeMinute) {
        this.timeMinute = timeMinute;
    }
}
