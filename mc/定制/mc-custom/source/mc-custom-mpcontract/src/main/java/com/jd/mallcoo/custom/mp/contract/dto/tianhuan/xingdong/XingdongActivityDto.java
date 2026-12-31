package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BannerInfoDto;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 型动计划活动DTO
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
public class XingdongActivityDto {

    /**
     * 活动ID
     */
    @JsonProperty("Id")
    private long id;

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
     * 活动状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    private String statusName;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    /**
     * 等级
     */
    @JsonProperty("Levels")
    private List<LevelInfoDto> levels;

    /**
     * 记录创建者用户名
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 记录更新者用户名
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 卡等级限制
     */
    @JsonProperty("IsCardTypeLimit")
    private  boolean hasCardTypeLimit;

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

    public boolean isHasCardTypeLimit() {
        return !CollectionUtils.isEmpty(this.cardTypeIds);
    }

    public List<Long> getCardTypeIds() {
        return cardTypeIds==null?new ArrayList<>():cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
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

    public List<LevelInfoDto> getLevels() {
        return levels;
    }

    public void setLevels(List<LevelInfoDto> levels) {
        this.levels = levels;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusName() {
        if (this.status == 1) {
            return "正常";
        } else if (this.status == 2) {
            return "冻结";
        } else {
            return "";
        }
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}