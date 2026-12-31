package com.jd.mallcoo.custom.contract.request.xtd.shop;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 商户额外字段列表查询请求
 */
public class ShopExtraFieldListRequest extends BasePageRequest {

    /**
     * 商户名称（模糊查询）
     */
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 街区ID
     */
    @ApiModelProperty(value = "街区ID")
    private Integer blockID;

    /**
     * 商户业态ID
     */
    @ApiModelProperty(value = "商户业态ID")
    private Integer commercialTypeID;

    /**
     * 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
     */
    @ApiModelProperty(value = "商户类型")
    private Integer shopType;

    /**
     * 商户类型是否取反查询：true-排除该类型，false/null-匹配该类型
     */
    @ApiModelProperty(value = "商户类型是否取反")
    private Boolean shopTypeNot;

    /**
     * 二级业态ID
     */
    @ApiModelProperty(value = "二级业态ID")
    private Integer subCommercialTypeID;

    /**
     * 特色服务/标签列表（命中任一即匹配）
     */
    @ApiModelProperty(value = "特色服务/标签列表")
    private List<String> tagList;

    /**
     * 排序：不传或其他值:默认按 Rank 权重降序; 1:拼音A-Z; 2:拼音Z-A; 3:开业时间倒序; 4:限时优惠(含优惠优先)
     */
    @ApiModelProperty(value = "排序：不传默认按 Rank 权重降序; 1:拼音A-Z; 2:拼音Z-A; 3:开业时间倒序; 4:限时优惠(含优惠优先)")
    private Integer sortType;

    /**
     * 楼层ID
     */
    @ApiModelProperty(value = "楼层ID")
    private Integer floorID;

    /**
     * 是否只查新店：true-仅查询 OpeningTime 在近6个月内的商户
     */
    @ApiModelProperty(value = "是否只查新店：true-仅查询开业时间在近6个月内的商户")
    private Boolean newShop;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Integer getBlockID() {
        return blockID;
    }

    public void setBlockID(Integer blockID) {
        this.blockID = blockID;
    }

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Boolean getShopTypeNot() {
        return shopTypeNot;
    }

    public void setShopTypeNot(Boolean shopTypeNot) {
        this.shopTypeNot = shopTypeNot;
    }

    public Integer getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(Integer subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public List<String> getTagList() {
        return tagList;
    }

    public void setTagList(List<String> tagList) {
        this.tagList = tagList;
    }

    public Integer getSortType() {
        return sortType;
    }

    public void setSortType(Integer sortType) {
        this.sortType = sortType;
    }

    public Boolean getNewShop() {
        return newShop;
    }

    public void setNewShop(Boolean newShop) {
        this.newShop = newShop;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }
}