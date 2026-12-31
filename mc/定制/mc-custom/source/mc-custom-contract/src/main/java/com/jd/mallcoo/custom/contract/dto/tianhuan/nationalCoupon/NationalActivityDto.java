package com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */
public class NationalActivityDto extends BaseNationalActivityDto{

    /**
     * 支付方式
     *
     */
    @JsonProperty("PaymentMethod")
    @ApiModelProperty(value = "支付方式",name = "PaymentMethod")
    private  int paymentMethod;
    /**
     * 说明
     */
    @JsonProperty("Info")
    @ApiModelProperty(value = "说明",name = "Info")
    private  String info;
    /**
     * 卡等级限制
     */
    @JsonProperty("CardTypeLimit")
    @ApiModelProperty(value = "卡等级限制",name = "CardTypeLimit")
    private List<Object> cardTypeLimit;

    /**
     * 图片
     */
    @JsonProperty("Pictures")
    @ApiModelProperty(value = "图片",name = "Pictures")
    private List<String> pictures;

    /**
     * 是否有勋章
     */
    @JsonProperty("NeedMedal")
    @ApiModelProperty(value = "用户是否有勋章",name = "NeedMedal")
    private  boolean needMedal;
    /**
     * 是否有勋章
     */
    @JsonProperty("HasMedal")
    @ApiModelProperty(value = "是否有勋章限制",name = "HasMedal")
    private boolean hasMedal;

    /**
     * 勋章ID
     */
    @JsonProperty("MedalId")
    @ApiModelProperty(value = "勋章ID",name = "MedalId")
    private Long medalId;

    /**
     * 勋章名称
     */
    @JsonProperty("MedalName")
    @ApiModelProperty(value = "勋章名称",name = "MedalName")
    private String medalName;
    /**
     * 勋章链接
     */
    @JsonProperty("MedalUrl")
    @ApiModelProperty(value = "勋章链接",name = "MedalUrl")
    private String medalUrl;

    public boolean isNeedMedal() {
        return needMedal;
    }

    public void setNeedMedal(boolean needMedal) {
        this.needMedal = needMedal;
    }

    public boolean isHasMedal() {
        return hasMedal;
    }

    public void setHasMedal(boolean hasMedal) {
        this.hasMedal = hasMedal;
    }

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public String getMedalName() {
        return medalName;
    }

    public void setMedalName(String medalName) {
        this.medalName = medalName;
    }

    public String getMedalUrl() {
        return medalUrl;
    }

    public void setMedalUrl(String medalUrl) {
        this.medalUrl = medalUrl;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public List<Object> getCardTypeLimit() {
        return cardTypeLimit;
    }

    public void setCardTypeLimit(List<Object> cardTypeLimit) {
        this.cardTypeLimit = cardTypeLimit;
    }

    public int getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(int paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }
}
