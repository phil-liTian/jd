package com.jd.paas.custom.api.contract.response.longpicture;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
public  class LongPictureDto {
    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    @ApiModelProperty("项目ID")
    private long mallId;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @ApiModelProperty("商户名称")
    private String shopName;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @ApiModelProperty("商户ID")
    private long shopId;

    /**
     * 商户logo
     */
    @JsonProperty("ShopLogo")
    @ApiModelProperty("商户logo")
    private String sShopLogo;

    /**
     * 商户楼层铺位号
     */
    @JsonProperty("ShopDoorNo")
    @ApiModelProperty("商户楼层铺位号")
    private String shopDoorNo;

    /**
     * 展示标题
     */
    @JsonProperty("Title")
    @ApiModelProperty("展示标题")
    private String title;

    /**
     * 外部链接
     */

    @JsonProperty("OuterLinkUrl")
    @ApiModelProperty("外部链接")
    private String outerLinkUrl;

    /**
     * 展示时间(开始)
     */
    @JsonProperty("ShowTimeStart")
    @ApiModelProperty("展示时间")
    private LocalDateTime showTimeStart;

    /**
     * 展示时间（结束）
     */
    @JsonProperty("ShowTimeEnd")
    @ApiModelProperty("展示时间")
    private LocalDateTime showTimeEnd;

    /**
     * 展示图片
     */
    @JsonProperty("Photo")
    @ApiModelProperty("展示图片")
    private String photo;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getsShopLogo() {
        return sShopLogo;
    }

    public void setsShopLogo(String sShopLogo) {
        this.sShopLogo = sShopLogo;
    }

    public String getShopDoorNo() {
        return shopDoorNo;
    }

    public void setShopDoorNo(String shopDoorNo) {
        this.shopDoorNo = shopDoorNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getOuterLinkUrl() {
        return outerLinkUrl;
    }

    public void setOuterLinkUrl(String outerLinkUrl) {
        this.outerLinkUrl = outerLinkUrl;
    }

    public LocalDateTime getShowTimeStart() {
        return showTimeStart;
    }

    public void setShowTimeStart(LocalDateTime showTimeStart) {
        this.showTimeStart = showTimeStart;
    }

    public LocalDateTime getShowTimeEnd() {
        return showTimeEnd;
    }

    public void setShowTimeEnd(LocalDateTime showTimeEnd) {
        this.showTimeEnd = showTimeEnd;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }
}
