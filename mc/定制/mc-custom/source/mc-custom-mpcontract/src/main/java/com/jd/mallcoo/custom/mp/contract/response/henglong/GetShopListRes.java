package com.jd.mallcoo.custom.mp.contract.response.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;


public class GetShopListRes  extends BaseDto {

    @ApiModelProperty(value = "商户编号")
    private String shopInfoNo;

    public String getShopInfoNo() {
        return shopInfoNo;
    }

    public void setShopInfoNo(String shopInfoNo) {
        this.shopInfoNo = shopInfoNo;
    }

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 商户自定义编号
     */
    @ApiModelProperty(value = "商户自定义编号")
    private String shopCode;

    //
    // 摘要:
    //     业态ID 一级
    @ApiModelProperty(value = "业态ID")
    private int commercialTypeID;
    //
    // 摘要:
    //     业态名称 一级
    @ApiModelProperty(value = "业态名称")
    private String commercialTypeName;
    //
    // 摘要:
    //     业态ID 二级
    @ApiModelProperty(value = "业态ID")
    private int subCommercialTypeID;
    //
    // 摘要:
    //     业态名称 二级
    @ApiModelProperty(value = "业态名称")
    private String subCommercialTypeName;
    /**
     * 主题业态ID 三级
     */
    @ApiModelProperty(value = "主题业态ID")
    private int themeCommercialTypeID;
    /**
     * 主题业态 三级
     */
    @ApiModelProperty(value = "主题业态")
    private String themeCommercialTypeName;

    /**
     * 主题ID
     */
    @ApiModelProperty(value = "主题ID")
    private int shopThemeID;
    /**
     * 主题名称
     */
    @ApiModelProperty(value = "主题名称")
    private String shopThemeName;

    /**
     * 状态 值为1表示启用，值为2表示停用
     */
    @ApiModelProperty(value = "状态 值为1表示启用，值为2表示停用")
    private Integer status;

    @ApiModelProperty(value = "上下架状态 值为1表示下架，值为0表示上架")
    private Integer hiddenStatus;

    /**
     * 数据同步状态
     * 1-正常：MP商户列表、CRM系统数据创建/更新同步均成功
     * 2-MP创建失败：MP商户列表创建/更新同步失败（MP失败则不继续向CRM创建）
     * 3-CRM创建失败：CRM系统创建
     * 4-更新失败：MP或CRM任一更新失败
     * 说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；
     * 仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
     */
    @ApiModelProperty(value = "数据同步状态")
    private Integer syncStatus;

    @ApiModelProperty(value = "数据同步状态")
    private Integer crmSyncStatus;

    /**
     * 卡优惠
     */
    @ApiModelProperty(value = "卡优惠")
    private String cardOffer;

    /**
     * 商户别名
     */
    @ApiModelProperty(value = "商户别名")
    private String secondaryName;

    public Integer getHiddenStatus() {
        return hiddenStatus;
    }

    public void setHiddenStatus(Integer hiddenStatus) {
        this.hiddenStatus = hiddenStatus;
    }

    public Integer getCrmSyncStatus() {
        return crmSyncStatus;
    }

    public void setCrmSyncStatus(Integer crmSyncStatus) {
        this.crmSyncStatus = crmSyncStatus;
    }

    public Integer getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(Integer syncStatus) {
        this.syncStatus = syncStatus;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public int getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(int commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public int getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(int subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public int getThemeCommercialTypeID() {
        return themeCommercialTypeID;
    }

    public void setThemeCommercialTypeID(int themeCommercialTypeID) {
        this.themeCommercialTypeID = themeCommercialTypeID;
    }

    public String getThemeCommercialTypeName() {
        return themeCommercialTypeName;
    }

    public void setThemeCommercialTypeName(String themeCommercialTypeName) {
        this.themeCommercialTypeName = themeCommercialTypeName;
    }

    public int getShopThemeID() {
        return shopThemeID;
    }

    public void setShopThemeID(int shopThemeID) {
        this.shopThemeID = shopThemeID;
    }

    public String getShopThemeName() {
        return shopThemeName;
    }

    public void setShopThemeName(String shopThemeName) {
        this.shopThemeName = shopThemeName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getCardOffer() {
        return cardOffer;
    }

    public void setCardOffer(String cardOffer) {
        this.cardOffer = cardOffer;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }
}
