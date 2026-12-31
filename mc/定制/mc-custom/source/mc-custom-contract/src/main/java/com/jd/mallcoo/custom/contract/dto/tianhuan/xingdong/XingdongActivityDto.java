package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BannerInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 */
public class XingdongActivityDto {
    /**
     * 活动名称
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "活动id", name = "Id")
    private long id;
    /**
     * 活动名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "活动名称", name = "Name")
    private String name;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    @ApiModelProperty(value = "活动开始时间", name = "StartTime")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    @ApiModelProperty(value = "活动结束时间", name = "EndTime")
    private LocalDateTime endTime;

    /**
     * 活动规则
     */
    @JsonProperty("Rule")
    @ApiModelProperty(value = "活动规则", name = "Rule")
    private String rule;

    /**
     * 参与的商户业态ID集合
     */
    @JsonProperty("Categories")
    @ApiModelProperty(value = "参与的商户业态ID集合", name = "Categories")
    private List<CategoryInfoDto> categories;

    /**
     * 分享标题
     */
    @JsonProperty("ShareTitle")
    @ApiModelProperty(value = "分享标题", name = "ShareTitle")
    private String shareTitle;

    /**
     * 分享图片
     */
    @JsonProperty("ShareImage")
    @ApiModelProperty(value = "分享图片", name = "ShareImage")
    private String shareImage;

    /**
     * 等级
     */
    @JsonProperty("Levels")
    @ApiModelProperty(value = "等级", name = "Levels")
    private List<LevelInfoDto> levels;

    /**
     * 活动状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    @ApiModelProperty(value = "活动状态 1:启用 2:禁用", name = "Status")
    private int status;

    /**
     * 记录创建时间
     */
    @JsonIgnore
    private LocalDateTime createTime;
    /**
     * 卡等级限制
     */
    @JsonProperty("CardTypeLimit")
    @ApiModelProperty(value = "卡等级限制",name = "CardTypeLimit")
    private List<Object> cardTypeLimit;
    /**
     * 卡等级ID集合
     */
    @JsonProperty("CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * 卡等级名称（以,隔开）
     */
    @JsonProperty("CardTypeNames")
    private String cardTypeNames;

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

    public String getCardTypeNames() {
        return cardTypeNames;
    }

    public void setCardTypeNames(String cardTypeNames) {
        this.cardTypeNames = cardTypeNames;
    }

    public List<Object> getCardTypeLimit() {
        return cardTypeLimit;
    }

    public void setCardTypeLimit(List<Object> cardTypeLimit) {
        this.cardTypeLimit = cardTypeLimit;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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

    public List<LevelInfoDto> getLevels() {
        return levels;
    }

    public void setLevels(List<LevelInfoDto> levels) {
        this.levels = levels;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
