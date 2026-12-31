package com.jd.paas.custom.mp.contract.response.dto.point;


import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * 会员领取
 */
public class MemberCardReceiveModel implements Serializable {
    public MemberCardReceiveModel() {
    }

    /**
     * 会员卡 主键
     */
    @ApiModelProperty(value = "会员卡ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 会员卡 主键
     */
    @ApiModelProperty(value = "会员卡ID")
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
     * 第三方卡关联代码
     */
    @ApiModelProperty(value = "第三方卡关联代码")
    private String code;
    /**
     * 卡样图片
     */
    @ApiModelProperty(value = "卡样图片")
    private String photo;

    /**
     * 元
     */
    @ApiModelProperty(value = "所需金额")
    private Double amount;

    /**
     * 积分
     */
    @ApiModelProperty(value = "所需积分")
    private Double bonus;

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

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
