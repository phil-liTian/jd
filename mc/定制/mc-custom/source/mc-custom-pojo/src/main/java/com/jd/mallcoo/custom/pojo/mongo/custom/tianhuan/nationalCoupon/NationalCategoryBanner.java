package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
@Document(collection = "THNationalCategoryBanner")
public class NationalCategoryBanner extends BaseMallIdEntity {

    /**
     * 分类id
     */
    @Field("CategoryId")
    private  long categoryId;


    /**
     * 标题
     */
    @Field("Title")
    private  String title;
    /**
     * 图片
     */
    @Field("Image")
    private String image;
    /**
     * 链接
     */
    @Field("LinkUrl")
    private String linkUrl;

    /**
     * 选择链接组件的ID
     */
    @Field(value = "SystemId")
    private String systemId;
    /**
     * 组件描述
     */
    @Field(value = "SystemDesc")
    private String systemDesc;
    /**
     * 开始 时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;
    /**
     * 适用人群
     */
    @Field(value = "UserGroup")
    private int userGroup;
    /**
     * 触发条件
     */
    @Field(value = "Trigger")
    private int trigger;
    /**
     * 状态
     */
    @Field(value = "Status")
    private  int status;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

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
