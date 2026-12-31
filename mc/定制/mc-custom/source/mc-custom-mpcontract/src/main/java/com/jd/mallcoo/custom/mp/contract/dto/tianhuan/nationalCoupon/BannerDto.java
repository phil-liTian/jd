package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.TriggerEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.UserGroupEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public class BannerDto {
    /**
     * 标题
     */
    @JsonProperty("Title")
    private String title;
    @JsonProperty("Id")
    private  long id;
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
     * 适用人群
     */
    @JsonProperty(value = "UserGroupName")
    private String userGroupName;
    /**
     * 触发条件
     */
    @JsonProperty(value = "Trigger")
    private int trigger;
    /**
     * 触发条件
     */
    @JsonProperty(value = "TriggerName")
    private String triggerName;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private  int status;

    /**
     * 状态
     */
    @JsonProperty("StatusName")
    private  String statusName;

    /**
     * 记录更新者id
     */
    @JsonProperty("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusName() {
        if (this.status == ActivityStatusEnum.NORMAL.getCode()) {
            return "正常";
        } else if (this.status == ActivityStatusEnum.FREEZE.getCode()) {
            return "冻结";
        } else {
            return "";
        }
    }
    public String getUserGroupName() {
        var userGroupEnum=CommonEnum.getEnumNoThrow(this.userGroup, UserGroupEnum.class);
        if(userGroupEnum!=null){
            return userGroupEnum.getDesc();
        }else{
            return "";
        }
    }

    public String getTriggerName() {
        var triggerEnum=CommonEnum.getEnumNoThrow(this.trigger, TriggerEnum.class);
        if(triggerEnum!=null){
            return triggerEnum.getDesc();
        }else{
            return "";
        }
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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
