package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public class UpdateNationalCategoryBannerRequest extends BaseIdRequest {


    /**
     * 标题
     */
    @JsonProperty("Title")
    private String title;
    /**
     * 分类id
     */
    @JsonProperty("CategoryId")
    private  long categoryId;
    /**
     * 图片
     */
    @JsonProperty("Image")
    private String image;
    /**
     * 链接
     */
    @JsonProperty("LinkUrl")
    private String linkUrl;

    /**
     * 选择链接组件的ID
     */
    @JsonProperty(value = "SystemId")
    private String systemId;
    /**
     * 组件描述
     */
    @JsonProperty(value = "SystemDesc")
    private String systemDesc;
    /**
     * 开始 时间
     */
    @JsonProperty(value = "StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonProperty(value = "EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 适用人群
     */
    @JsonProperty(value = "UserGroup")
    private int userGroup;
    /**
     * 触发条件
     */
    @JsonProperty(value = "Trigger")
    private int trigger;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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

    public int getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(int userGroup) {
        this.userGroup = userGroup;
    }

    public int getTrigger() {
        return trigger;
    }

    public void setTrigger(int trigger) {
        this.trigger = trigger;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(String linkUrl) {
        this.linkUrl = linkUrl;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }
}
