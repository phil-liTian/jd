package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-15
 */
public class InviteNewActivityDto extends BaseInviteNewActivityDto{
    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    @ApiModelProperty(value = "背景图",name = "Background")
    private String background;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    @ApiModelProperty(value = "图片",name = "Pictures")
    private List<String> pictures;
    /**
     * 规则
     */
    @JsonProperty(value = "Rule")
    @ApiModelProperty(value = "规则",name = "Rule")
    private String rule;
    /**
     * 商户券
     */
    @JsonProperty(value = "Coupons")
    @ApiModelProperty(value = "商户券",name = "Coupons")
    private List<InviteNewActivityCouponDto> coupons;

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }

    public List<InviteNewActivityCouponDto> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<InviteNewActivityCouponDto> coupons) {
        this.coupons = coupons;
    }
}
