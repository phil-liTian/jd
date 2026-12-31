package com.jd.mallcoo.custom.mp.contract.response.hjactivity;
import io.swagger.annotations.ApiModelProperty;

public class CardDepositBonusConfigDTO {

    /**
     * 会员卡 主键
     */
    @ApiModelProperty(value = "id")
    private Long id;

    /**
     * 会员卡名称
     */
    @ApiModelProperty(value = "Title")
    private String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @ApiModelProperty(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 需支付积分
     */
    @ApiModelProperty(value = "Bonus")
    private Long bonus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Long getBonus() {
        return bonus;
    }

    public void setBonus(Long bonus) {
        this.bonus = bonus;
    }
}
