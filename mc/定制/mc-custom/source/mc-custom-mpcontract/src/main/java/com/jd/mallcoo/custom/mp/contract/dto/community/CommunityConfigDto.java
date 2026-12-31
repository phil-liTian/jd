package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class CommunityConfigDto extends RecommendCircleConfigDto {
    /**
     *建塘提示文案
     */
    @JsonProperty(value = "ApplyCircleTip")
    private String applyCircleTip;
    /**
     * 塘热力值计算
     */
    @JsonProperty(value = "CircleThermalValue")
    private  CircleThermalValueDto circleThermalValue;
    /**
     * 塘热力值计算
     */
    @JsonProperty(value = "ArticleThermalValue")
    private  ArticleThermalValueDto articleThermalValue;
    /**
     * 标签Banner
     */
    @JsonProperty(value = "TagBanners")
    private List<TagBannerDto> tagBanners;
    /**
     * banner
     */
    @JsonProperty(value = "Banners")
    private List<ImageTextInfoDto> banners;
    /**
     * 推荐塘
     */
    @JsonProperty(value = "RecommendCircles")
    private  List<RecommendCircleDto> recommendCircles;

    /**
     * 日志
     */
    @JsonProperty(value = "Logs")
    private List<OperateLogDto> logs;

    /**
     * Banner高度
     */
    @JsonProperty(value = "BannerHeight")
    private long bannerHeight;
    /**
     * 活动占位
     */
    @JsonProperty("ActivityPlaceholder")
    @ApiModelProperty(name = "ActivityPlaceholder", value = "活动占位")
    private ImageTextInfoDto activityPlaceholder;
    /**
     * 优惠占位
     */
    @JsonProperty("PromotionPlaceholder")
    @ApiModelProperty(name = "PromotionPlaceholder", value = "优惠占位")
    private ImageTextInfoDto promotionPlaceholder;

    /**
     * 团购占位
     */
    @JsonProperty("TuanPlaceholder")
    @ApiModelProperty(name = "TuanPlaceholder", value = "团购占位")
    private ImageTextInfoDto tuanPlaceholder;
    /**
     * 自动推荐帖热力值取值范围
     * 是几表示几天
     */
    @JsonProperty(value = "ThermalValueRange")
    private int thermalValueRange;

    public int getThermalValueRange() {
        return thermalValueRange;
    }

    public void setThermalValueRange(int thermalValueRange) {
        this.thermalValueRange = thermalValueRange;
    }

    public ImageTextInfoDto getPromotionPlaceholder() {
        return promotionPlaceholder;
    }

    public void setPromotionPlaceholder(ImageTextInfoDto promotionPlaceholder) {
        this.promotionPlaceholder = promotionPlaceholder;
    }

    public ImageTextInfoDto getTuanPlaceholder() {
        return tuanPlaceholder;
    }

    public void setTuanPlaceholder(ImageTextInfoDto tuanPlaceholder) {
        this.tuanPlaceholder = tuanPlaceholder;
    }

    public ImageTextInfoDto getActivityPlaceholder() {
        return activityPlaceholder;
    }

    public void setActivityPlaceholder(ImageTextInfoDto activityPlaceholder) {
        this.activityPlaceholder = activityPlaceholder;
    }

    public long getBannerHeight() {
        return bannerHeight;
    }

    public void setBannerHeight(long bannerHeight) {
        this.bannerHeight = bannerHeight;
    }

    public String getApplyCircleTip() {
        return applyCircleTip;
    }

    public void setApplyCircleTip(String applyCircleTip) {
        this.applyCircleTip = applyCircleTip;
    }

    public CircleThermalValueDto getCircleThermalValue() {
        return circleThermalValue;
    }

    public void setCircleThermalValue(CircleThermalValueDto circleThermalValue) {
        this.circleThermalValue = circleThermalValue;
    }

    public ArticleThermalValueDto getArticleThermalValue() {
        return articleThermalValue;
    }

    public void setArticleThermalValue(ArticleThermalValueDto articleThermalValue) {
        this.articleThermalValue = articleThermalValue;
    }

    public List<TagBannerDto> getTagBanners() {
        return tagBanners;
    }

    public void setTagBanners(List<TagBannerDto> tagBanners) {
        this.tagBanners = tagBanners;
    }

    public List<ImageTextInfoDto> getBanners() {
        return banners;
    }

    public void setBanners(List<ImageTextInfoDto> banners) {
        this.banners = banners;
    }

    public List<RecommendCircleDto> getRecommendCircles() {
        return recommendCircles;
    }

    public void setRecommendCircles(List<RecommendCircleDto> recommendCircles) {
        this.recommendCircles = recommendCircles;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }
}
