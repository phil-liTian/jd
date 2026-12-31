package com.jd.mallcoo.custom.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商户额外字段列表项DTO（C端轻量）
 * 返回商户ID、商户名称、Logo、是否含优惠、开业时间
 */
@ApiModel("商户额外字段列表项")
public class ShopExtraFieldListItemDto {

    @ApiModelProperty("商户ID")
    @JsonProperty("ShopID")
    private Long shopId;

    @ApiModelProperty("商户名称")
    @JsonProperty("ShopName")
    private String shopName;

    @ApiModelProperty("商户Logo")
    @JsonProperty("Logo")
    private String logo;

    @ApiModelProperty("地址")
    @JsonProperty("Address")
    private String address;

    @ApiModelProperty("楼层列表（用于计算 FloorName）")
    @JsonProperty("ShopFloorList")
    private List<ShopFloorDto> shopFloorList;

    @ApiModelProperty("街区")
    @JsonProperty("BlockName")
    private String blockName;

    @ApiModelProperty("特色服务/标签列表")
    @JsonProperty("TagList")
    private List<String> tagList;

    @ApiModelProperty("是否含优惠（HasGift/HasPromotion/HasActivity/HasGroupon 任一为 true 即 true）")
    @JsonProperty("HasDiscount")
    private Boolean hasDiscount;

    @ApiModelProperty("开业时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("OpeningTime")
    private LocalDateTime openingTime;

    @ApiModelProperty("是否新店：openingTime 在近6个月内为 true")
    @JsonProperty("NewShop")
    public Boolean getNewShop() {
        return openingTime != null && openingTime.isAfter(LocalDateTime.now().minusMonths(6));
    }

    public void setNewShop(Boolean newShop) {
        // 计算字段，忽略外部设值
    }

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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public Boolean getHasDiscount() {
        return hasDiscount;
    }

    public void setHasDiscount(Boolean hasDiscount) {
        this.hasDiscount = hasDiscount;
    }

    public LocalDateTime getOpeningTime() {
        return openingTime;
    }

    public void setOpeningTime(LocalDateTime openingTime) {
        this.openingTime = openingTime;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    @ApiModelProperty("楼层名称，多个楼层以逗号隔开")
    @JsonProperty("FloorName")
    public String getFloorName() {
        if (shopFloorList == null || shopFloorList.isEmpty()) {
            return null;
        }
        return shopFloorList.stream()
                .filter(f -> f.getFloorName() != null)
                .map(ShopFloorDto::getFloorName)
                .collect(Collectors.joining(","));
    }

    public List<ShopFloorDto> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloorDto> shopFloorList) {
        this.shopFloorList = shopFloorList;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public List<String> getTagList() {
        return tagList;
    }

    public void setTagList(List<String> tagList) {
        this.tagList = tagList;
    }
}