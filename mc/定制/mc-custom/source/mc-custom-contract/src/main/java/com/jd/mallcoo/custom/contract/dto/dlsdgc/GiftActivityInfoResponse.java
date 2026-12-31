package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:15
 */
public class GiftActivityInfoResponse {

    /**活动名称*/
    @ApiModelProperty(value = "活动名称")
    private String name;

    /**背景图片*/
    @ApiModelProperty(value = "背景图片")
    private String image;

    /**
     * 兑礼详情
     */
    @ApiModelProperty("兑礼详情")
    private String describe;

    /**
     * 活动规则
     */
    @ApiModelProperty("活动规则")
    private String exchangeRules;

    /**活动状态   //进行中 1
     //已下线 0*/
    @ApiModelProperty(value = "活动状态")
    private Integer status;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getDescribe() {
        return describe;
    }

    public void setDescribe(String describe) {
        this.describe = describe;
    }

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
