package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.jd.mallcoo.custom.pojo.mongo.base.BannerInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 型动计划活动管理实体类
 * @author liuxiaoqing45
 * @date 2026-01-07
 */
@Document(collection = "THXingdongActivity")
public class XingdongActivity extends BaseMallIdEntity {

    /**
     * 活动名称
     */
    @Field("Name")
    private String name;

    /**
     * 活动开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 活动规则
     */
    @Field("Rule")
    private String rule;

    /**
     * 参与的商户业态ID集合
     */
    @Field("Categories")
    private List<CategoryInfo> categories;

    /**
     * 分享标题
     */
    @Field("ShareTitle")
    private String shareTitle;

    /**
     * 分享图片
     */
    @Field("ShareImage")
    private String shareImage;

    /**
     * 等级
     */
    @Field("Levels")
    private List<LevelInfo> levels;
    /**
     * 活动状态 1:启用 2:禁用
     */
    @Field("Status")
    private int status;
    /**
     * 卡等级ID集合
     */
    @Field("CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * 卡等级名称（以,隔开）
     */
    @Field("CardTypeNames")
    private String cardTypeNames;

    /**
     * 轮播图
     */
    @Field("Banners")
    private  List<BannerInfo> banners;

    public List<BannerInfo> getBanners() {
        return banners;
    }

    public void setBanners(List<BannerInfo> banners) {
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

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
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

    public List<CategoryInfo> getCategories() {
        return categories;
    }

    public void setCategories(List<CategoryInfo> categories) {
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

    public List<LevelInfo> getLevels() {
        return levels;
    }

    public void setLevels(List<LevelInfo> levels) {
        this.levels = levels;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}