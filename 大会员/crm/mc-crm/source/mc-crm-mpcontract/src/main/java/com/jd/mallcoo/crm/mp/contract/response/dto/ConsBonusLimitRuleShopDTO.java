package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

public class ConsBonusLimitRuleShopDTO {

    @ApiModelProperty(value = "商户ID")
    private Long shopId;

    @ApiModelProperty(value = "商户名称")
    private String shopName;
    /**
     * 拼音
     */
    @ApiModelProperty(value = "拼音")
    private String pinyin;

    /**
     * 商家编号
     */
    @ApiModelProperty(value = "商家编号")
    private String shopCode;

    /**
     * 业态ID 一级
     */
    @ApiModelProperty(value = "业态ID 一级")
    private Integer commercialTypeId;

    /**
     * 业态名称 一级
     */
    @ApiModelProperty(value = "业态名称 一级")
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @ApiModelProperty(value = "业态ID 二级")
    private Integer subCommercialTypeId;

    /**
     * 业态名称 二级
     */
    @ApiModelProperty(value = "业态名称 二级")
    private String subCommercialTypeName;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getPinyin() {
        return pinyin;
    }

    public void setPinyin(String pinyin) {
        this.pinyin = pinyin;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }
}
