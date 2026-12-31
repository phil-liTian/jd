package com.jd.mallcoo.custom.contract.response.hjpointsmall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 用户可兑换礼品响应
 */
public class HJRedeemableGiftResponse {

    @ApiModelProperty(value = "第三方商品ID", name = "GiftId")
    @JsonProperty("GiftId")
    private String giftId;

    @ApiModelProperty(value = "商品名称", name = "GiftName")
    @JsonProperty("GiftName")
    private String giftName;

    @ApiModelProperty(value = "商品图片", name = "GiftImage")
    @JsonProperty("GiftImage")
    private String giftImage;

    @ApiModelProperty(value = "商品详情地址", name = "DetailUrl")
    @JsonProperty("DetailUrl")
    private String detailUrl;

    @ApiModelProperty(value = "用户卡级对应所需积分（现价）", name = "RequiredPoints")
    @JsonProperty("RequiredPoints")
    private Long requiredPoints;

    public String getGiftId() {
        return giftId;
    }

    public void setGiftId(String giftId) {
        this.giftId = giftId;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getGiftImage() {
        return giftImage;
    }

    public void setGiftImage(String giftImage) {
        this.giftImage = giftImage;
    }

    public Long getRequiredPoints() {
        return requiredPoints;
    }

    public void setRequiredPoints(Long requiredPoints) {
        this.requiredPoints = requiredPoints;
    }

    public String getDetailUrl() {
        return detailUrl;
    }

    public void setDetailUrl(String detailUrl) {
        this.detailUrl = detailUrl;
    }
}