package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
public class InviteNewActivityCouponDto {
    /**
     * id
     */
    @JsonProperty(value = "ID")
    @ApiModelProperty(value = "ID",name = "ID")
    private long id;
    //region 券信息
    /**
     * 券
     */
    @JsonProperty(value = "CouponName")
    @ApiModelProperty(value = "券",name = "CouponName")
    private String couponName;
    /**
     * 券副标题
     */
    @JsonProperty(value = "CouponSubtitle")
    @ApiModelProperty(value = "券副标题",name = "CouponSubtitle")
    private String couponSubtitle;
    ///**
    // * 券投放ID
    // */
    //@JsonProperty(value = "PutID")
    //@ApiModelProperty(value = "券投放ID",name = "PutID")
    //private long putID;

    /**
     * 券模板ID
     */
    @JsonProperty(value = "RuleID")
    @ApiModelProperty(value = "券模板ID",name = "RuleID")
    private long ruleID;
    ///**
    // * 投放量
    // */
    //@JsonProperty(value = "PutInCount")
    //private int putInCount;
    //
    ///**
    // * 派发数量
    // * 单次派发数量
    // */
    //@JsonProperty(value = "RewardCount")
    //private int rewardCount;
    /**
     * 剩余量
     */
    @JsonProperty(value = "RemainCount")
    @ApiModelProperty(value = "剩余量",name = "RemainCount")
    private int remainCount;
    //endregion
    //region 商户信息
    /**
     * 商户ID
     */
    @JsonProperty(value = "ShopId")
    @ApiModelProperty(value = "商户ID",name = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    @ApiModelProperty(value = "商户名称",name = "ShopName")
    private String shopName;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    @ApiModelProperty(value = "商户logo",name = "ShopLogo")
    private String shopLogo;

    /**
     * 商户头图
     */
    @JsonProperty(value = "ShopPhoto")
    @ApiModelProperty(value = "商户头图",name = "ShopPhoto")
    private String shopPhoto;
    //endregion
    //region 额外字段
    /**
     * 分享图
     */
    @JsonProperty(value = "SharePicture")
    @ApiModelProperty(value = "分享图",name = "SharePicture")
    private String sharePicture;
    //endregion

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponSubtitle() {
        return couponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        this.couponSubtitle = couponSubtitle;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }
    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }

    public String getSharePicture() {
        return sharePicture;
    }

    public void setSharePicture(String sharePicture) {
        this.sharePicture = sharePicture;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
