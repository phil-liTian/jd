package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

public class ShopDTO {
    /**
     * 集团Id
     */
    @ApiModelProperty(value = "集团Id")
    private Long groupId;
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;
    /**
     * 商户Id
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopId;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String name;
    /**
     * 商户名称拼音
     */
    @ApiModelProperty(value = "商户名称拼音")
    private String pinyin;
    /**
     * 商户code
     */
    @ApiModelProperty(value = "商户code")
    private String shopCode;
    /**
     * 商户logo
     */
    @ApiModelProperty(value = "商户logo")
    private String logo;
    /**
     * 商户状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @ApiModelProperty(value = "商户状态")
    private Integer bizStatus;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }


}
