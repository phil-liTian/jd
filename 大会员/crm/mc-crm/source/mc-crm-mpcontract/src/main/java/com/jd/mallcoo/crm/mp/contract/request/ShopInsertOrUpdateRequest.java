package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class ShopInsertOrUpdateRequest {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID
     */
    @NotNull
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 项目ID
     */
    @NotNull
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;

    /**
     * 名称
     */
    @NotBlank
    @Length(max = 25)
    @ApiModelProperty(value = "名称", required = true)
    private String name;

    /**
     * 补充名称
     */
    @Length(max = 25)
    @ApiModelProperty(value = "补充名称")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @Length(max = 50)
    @ApiModelProperty(value = "快速查询号")
    private String searchNum;

    /**
     * 拼音
     */
    @NotBlank
    @Length(max = 100)
    @ApiModelProperty(value = "拼音", required = true)
    private String pinyin;

    /**
     * 商家编号
     */
    @Length(max = 50)
    @ApiModelProperty(value = "商家编号")
    private String shopCode;

    /**
     * 业态ID 一级
     */
    @NotNull
    @ApiModelProperty(value = "业态ID 一级", required = true)
    private Integer commercialTypeId;

    /**
     * 业态名称 一级
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "业态名称 一级", required = true)
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @NotNull
    @ApiModelProperty(value = "业态ID 二级", required = true)
    private Integer subCommercialTypeId;

    /**
     * 业态名称 二级
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "业态名称 二级", required = true)
    private String subCommercialTypeName;

    /**
     * 商户类型
     */
    @NotNull
    @InList(value = {1, 2, 3, 4, 5})
    @ApiModelProperty(value = "商户类型，1-普通，2-餐饮，3-影院，4-KTV，5-冰场", required = true)
    private Integer shopType;

    /**
     * 商户模式
     */
    @ApiModelProperty(value = "商户模式")
    private Integer shopMode;

    /**
     * Logo
     */
    @Length(max = 50)
    @ApiModelProperty(value = "Logo")
    private String logo;

    /**
     * 商户、品牌宣传图片(头图)
     */
    @Length(max = 50)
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
    @Length(max = 150)
    @ApiModelProperty(value = "简介")
    private String bizDesc;

    /**
     * 地址
     */
    @Length(max = 50)
    @ApiModelProperty(value = "地址")
    private String address;

    /**
     * 外部系统商户ID
     */
    @Length(max = 32)
    @ApiModelProperty(value = "外部系统商户ID")
    private String thirdShopId;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
