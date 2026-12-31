package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

@ApiModel(value = "积分回滚")
public class BonusRollBackDTO {
    /**
     * 当前可用积分(异步加积分该值无效)
     */
    @ApiModelProperty(value = "当前可用积分(异步加积分该值无效)")
    private BigDecimal bonus ;

    /**
     * 变更积分
     */
    @ApiModelProperty(value = "变更积分")
    private BigDecimal getBonus ;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNO ;

    /**
     * 手机号码
     */
    @ApiModelProperty(value = "手机号码")
    private String mobile ;

    /**
     * 卡级Id
     */
    @ApiModelProperty(value = "卡级Id")
    private Long cardTypeId;

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getGetBonus() {
        return getBonus;
    }

    public void setGetBonus(BigDecimal getBonus) {
        this.getBonus = getBonus;
    }

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }
}
