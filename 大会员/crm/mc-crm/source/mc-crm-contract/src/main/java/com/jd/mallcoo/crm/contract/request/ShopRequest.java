package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

public class ShopRequest {
    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopId;
    /**
     * 【必填】所在商场ID
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    @NotNull
    private Long projectId;
    /**
     * 【新增时必填】名称
     */
    @ApiModelProperty(value = "【新增时必填】名称")
    @NotNull
    private String name;

    /**
     * 【新增时必填】商户类型【1：普通商户，非餐饮影院ktv；2：餐饮；3：影院；4：KTV；5：冰场；】
     */
    @ApiModelProperty(value = "【新增时必填】商户类型【1：普通商户，非餐饮影院ktv；2：餐饮；3：影院；4：KTV；5：冰场；】")
    @NotNull
    private Integer shopType;

    /**
     * 【必填】外部系统商户ID
     */
    @ApiModelProperty(value = "【必填】外部系统商户ID")
    private String thirdShopId;

    /**
     * 【新增时必填】外部系统业态二级ID
     */
    @ApiModelProperty(value = "【新增时必填】外部系统业态二级ID")
    private String thirdMallCategoryId;

    /**
     * 状态【1：正常或启用,2：冻结或禁用】
     */
    @ApiModelProperty(value = "状态【1：正常或启用,2：冻结或禁用】，不修改装传null")
    private Integer bizStatus;

    /**
     * 补充名称(门店名称)(别名)
     */
    @ApiModelProperty(value = "补充名称(门店名称)(别名)")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @ApiModelProperty(value = "快速查询号")
    private String searchNum;

    /**
     * 简介
     */
    @ApiModelProperty(value = "简介")
    private String desc;

    /**
     * 地址
     */
    @ApiModelProperty(value = "地址")
    private String address;

    /**
     * 业态Code 一级 ，默认值为0
     */
    @ApiModelProperty(value = "业态Code 一级 ，默认值为0")
    private Integer commercialTypeCode;

    /**
     * 业态Code 二级，默认值为0
     */
    @ApiModelProperty(value = "业态Code 二级，默认值为0")
    private Integer subCommercialTypeCode;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public String getThirdShopId() {
        return thirdShopId;
    }

    public void setThirdShopId(String thirdShopId) {
        this.thirdShopId = thirdShopId;
    }

    public String getThirdMallCategoryId() {
        return thirdMallCategoryId;
    }

    public void setThirdMallCategoryId(String thirdMallCategoryId) {
        this.thirdMallCategoryId = thirdMallCategoryId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Integer getCommercialTypeCode() {
        return commercialTypeCode;
    }

    public void setCommercialTypeCode(Integer commercialTypeCode) {
        this.commercialTypeCode = commercialTypeCode;
    }

    public Integer getSubCommercialTypeCode() {
        return subCommercialTypeCode;
    }

    public void setSubCommercialTypeCode(Integer subCommercialTypeCode) {
        this.subCommercialTypeCode = subCommercialTypeCode;
    }
}
