package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新增塘
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class NewCircleRequest extends CircleOrDraftCircleRequest {
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：个人塘；2：商家塘；3：商家分塘）")
    private Integer type;
    /**
     * 名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name",value = "名称")
    private String name;
    /**
     * 简介
     */
    @JsonProperty(value = "BriefIntro")
    @ApiModelProperty(name = "BriefIntro",value = "简介")
    private String briefIntro;
    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    @ApiModelProperty(name = "Background",value = "背景图")
    private String background;
    /**
     * 标签ID
     */
    @JsonProperty(value = "TagId")
    @ApiModelProperty(name = "TagId",value = "标签ID")
    private long tagId;
    /**
     * 商户资料
     */
    @JsonProperty(value = "ShopData")
    @ApiModelProperty(name = "ShopData",value = "商户资料")
    private String shopData;
    /**
     * 是否展示商家信息
     */
    @JsonProperty(value = "HasShowShopInfo")
    @ApiModelProperty(name = "HasShowShopInfo",value = "是否展示商家信息")
    private boolean hasShowShopInfo;

    public String getShopData() {
        return shopData;
    }

    public void setShopData(String shopData) {
        this.shopData = shopData;
    }

    public boolean isHasShowShopInfo() {
        return hasShowShopInfo;
    }

    public void setHasShowShopInfo(boolean hasShowShopInfo) {
        this.hasShowShopInfo = hasShowShopInfo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }
}
