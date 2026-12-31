package com.jd.mallcoo.custom.contract.response.henglong;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetShopDetailResponse extends GetShopListResponse {

    //
    // 摘要:
    //     营业时间
    @ApiModelProperty(value = "营业时间")
    private String businessHours;
    //
    // 摘要:
    //     商户电话列表
    @ApiModelProperty(value = "商户电话列表")
    private List<String> telPhoneList;

    //
    // 摘要:
    //     简介
    @ApiModelProperty(value = "简介")
    private String desc;

//    /**
//     * 图例 / 存入图例ID
//     */
//    @ApiModelProperty(value = "图例")
//    private List<ShopLegendModel> legendInfoList;

    /**
     * 分类标签
     */
    @ApiModelProperty(value = "分类标签")
    private List<String> categoryTagInfoList;

    /**
     * 商户Banner图
     */
    @ApiModelProperty(value = "商户轮播图")
    private List<String> bannerList;

    /**
     * 关联商户 推荐商户
     * RecommendShopInfoModel
     */
    @ApiModelProperty(value = "推荐商户")
    private List<ShopLegendModel> recommendShopList;

    /**
     * 关联活动 推荐活动
     */
    @ApiModelProperty(value = "推荐活动")
    private List<ShopActivityModel> recommendActivityList;

    /**
     * 关联菜品 推荐菜品
     */
    @ApiModelProperty(value = "推荐菜品")
    private List<ShopProductModel> recommendDishes;


    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public List<String> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<String> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public List<String> getCategoryTagInfoList() {
        return categoryTagInfoList;
    }

    public void setCategoryTagInfoList(List<String> categoryTagInfoList) {
        this.categoryTagInfoList = categoryTagInfoList;
    }

    public List<String> getBannerList() {
        return bannerList;
    }

    public void setBannerList(List<String> bannerList) {
        this.bannerList = bannerList;
    }

    public List<ShopLegendModel> getRecommendShopList() {
        return recommendShopList;
    }

    public void setRecommendShopList(List<ShopLegendModel> recommendShopList) {
        this.recommendShopList = recommendShopList;
    }

    public List<ShopActivityModel> getRecommendActivityList() {
        return recommendActivityList;
    }

    public void setRecommendActivityList(List<ShopActivityModel> recommendActivityList) {
        this.recommendActivityList = recommendActivityList;
    }

    public List<ShopProductModel> getRecommendDishes() {
        return recommendDishes;
    }

    public void setRecommendDishes(List<ShopProductModel> recommendDishes) {
        this.recommendDishes = recommendDishes;
    }
//
//    public List<ShopLegendModel> getLegendInfoList() {
//        return legendInfoList;
//    }
//
//    public void setLegendInfoList(List<ShopLegendModel> legendInfoList) {
//        this.legendInfoList = legendInfoList;
//    }
}
