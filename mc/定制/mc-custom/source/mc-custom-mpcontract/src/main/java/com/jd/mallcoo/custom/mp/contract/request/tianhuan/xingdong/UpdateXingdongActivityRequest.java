package com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BannerInfoDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong.CategoryInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong.LevelInfoDto;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 更新型动计划活动请求
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
public class UpdateXingdongActivityRequest extends BaseIdRequest {

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 活动规则
     */
    @JsonProperty("Rule")
    private String rule;
    /**
     * 参与的商户业态ID集合
     */
    @JsonProperty("Categories")
    private List<CategoryInfoDto> categories;

    /**
     * 分享标题
     */
    @JsonProperty("ShareTitle")
    private String shareTitle;

    /**
     * 分享图片
     */
    @JsonProperty("ShareImage")
    private String shareImage;

    /**
     * 等级
     */
    @JsonProperty("Levels")
    private List<LevelInfoDto> levels;


    /**
     * 卡等级ID集合
     */
    @JsonProperty("CardTypeIds")
    private List<Long> cardTypeIds;
    /**
     * 轮播图
     */
    @JsonProperty("Banners")
    private  List<BannerInfoDto> banners;

    public List<BannerInfoDto> getBanners() {
        return banners;
    }

    public void setBanners(List<BannerInfoDto> banners) {
        this.banners = banners;
    }

    public List<Long> getCardTypeIds() {
        return cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public List<LevelInfoDto> getLevels() {
        return levels;
    }

    public void setLevels(List<LevelInfoDto> levels) {
        this.levels = levels;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }

    public List<CategoryInfoDto> getCategories() {
        return categories;
    }

    public void setCategories(List<CategoryInfoDto> categories) {
        this.categories = categories;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareImage() {
        return shareImage;
    }

    public void setShareImage(String shareImage) {
        this.shareImage = shareImage;
    }
}