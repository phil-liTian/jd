package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.mp.contract.request.TelPhone;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
@ApiModel
public class ShopDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String name;

    /**
     * 补充名称
     */
    @ApiModelProperty(value = "补充名称")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @ApiModelProperty(value = "快速查询号")
    private String searchNum;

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

    /**
     * 商户类型
     */
    @ApiModelProperty(value = "商户类型")
    private Integer shopType;

    /**
     * 商户模式
     */
    @ApiModelProperty(value = "商户模式")
    private Integer shopMode;

    /**
     * Logo
     */
    @ApiModelProperty(value = "Logo")
    private String logo;

    /**
     * 商户、品牌宣传图片(头图)
     */
    @ApiModelProperty(value = "商户、品牌宣传图片(头图)")
    private String photo;

    /**
     * 商户电话列表
     */
    @ApiModelProperty(value = "商户电话列表")
    private List<TelPhone> telPhoneList;

    /**
     * 简介
     */
    @ApiModelProperty(value = "简介")
    private String bizDesc;

    /**
     * 排序字段、权重
     */
    @ApiModelProperty(value = "排序字段、权重")
    private Integer rank;

    /**
     * 地址
     */
    @ApiModelProperty(value = "地址")
    private String address;

    /**
     * 外部系统商户ID
     */
    @ApiModelProperty(value = "外部系统商户ID")
    private String thirdShopId;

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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Integer getShopMode() {
        return shopMode;
    }

    public void setShopMode(Integer shopMode) {
        this.shopMode = shopMode;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public List<TelPhone> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getThirdShopId() {
        return thirdShopId;
    }

    public void setThirdShopId(String thirdShopId) {
        this.thirdShopId = thirdShopId;
    }
}
