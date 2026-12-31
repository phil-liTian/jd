package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 商户额外字段分页查询请求
 */
public class ShopExtraFieldPageRequest extends BasePageRequest {

    /**
     * 商户名称（模糊查询）
     */
    @JsonProperty("ShopName")
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 商户编号（模糊查询）
     */
    @JsonProperty("ShopCode")
    @ApiModelProperty(value = "商户编号")
    private String shopCode;

    /**
     * 街区ID（下拉框单选）
     */
    @JsonProperty("BlockID")
    @ApiModelProperty(value = "街区ID")
    private Integer blockID;

    /**
     * 商户业态ID（下拉框单选）
     */
    @JsonProperty("CommercialTypeID")
    @ApiModelProperty(value = "商户业态ID")
    private Integer commercialTypeID;

    /**
     * 特色服务（下拉框单选）
     */
    @JsonProperty("Tag")
    @ApiModelProperty(value = "特色服务标签")
    private String tag;

    /**
     * 楼层ID（下拉框单选）
     */
    @JsonProperty("FloorID")
    @ApiModelProperty(value = "楼层ID")
    private Integer floorID;

    /**
     * 开业时间-开始
     */
    @JsonProperty("OpeningTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "开业时间-开始")
    private LocalDateTime openingTimeStart;

    /**
     * 开业时间-结束
     */
    @JsonProperty("OpeningTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "开业时间-结束")
    private LocalDateTime openingTimeEnd;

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

    public String getTag() {
        return tag;
    }

    public void setTag(String tag) {
        this.tag = tag;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }

    public LocalDateTime getOpeningTimeStart() {
        return openingTimeStart;
    }

    public void setOpeningTimeStart(LocalDateTime openingTimeStart) {
        this.openingTimeStart = openingTimeStart;
    }

    public LocalDateTime getOpeningTimeEnd() {
        return openingTimeEnd;
    }

    public void setOpeningTimeEnd(LocalDateTime openingTimeEnd) {
        this.openingTimeEnd = openingTimeEnd;
    }
}