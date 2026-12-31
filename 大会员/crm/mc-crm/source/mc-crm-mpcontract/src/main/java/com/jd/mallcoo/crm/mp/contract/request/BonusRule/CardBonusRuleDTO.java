package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 会员卡类型
 * @author gelian
 * @date 2020/9/9 20:17
 */
@ApiModel(value = "会员卡类型")
public class CardBonusRuleDTO {
    /**
     * 会员卡Id
     */
    @ApiModelProperty(value = "会员卡Id")
    private Long cardId;

    /**
     * 会员卡名称
     */
    @ApiModelProperty(value = "会员卡名称")
    private String title;

    /**
     * 倍率
     */
    @ApiModelProperty(value = "倍率")
    private BigDecimal multiple;

    public Long getCardId() {
        return cardId;
    }

    public void setCardId(Long cardId) {
        this.cardId = cardId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }
}
