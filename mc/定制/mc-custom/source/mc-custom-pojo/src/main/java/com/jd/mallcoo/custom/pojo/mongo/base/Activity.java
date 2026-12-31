package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

public class Activity {
    @Field("EndTime")
   private String endTime;
    @Field("ID")
   private Long iD;
    @Field("IsNeedSign")
   private Boolean isNeedSign;
    @Field("Name")
   private String name;
    @Field("ShowEndTime")
   private String showEndTime;
    @Field("ShowStartTime")
   private String showStartTime;
    @Field("StartTime")
   private String startTime;
    @Field("Status")
   private Integer status;
    @Field("UpdateTime")
   private String updateTime;
    @Field("Updator")
   private String updator;
    @Field("UpdatorID")
   private Long updatorID;

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public Long getiD() {
        return iD;
    }

    public void setiD(Long iD) {
        this.iD = iD;
    }

    public Boolean getIsNeedSign() {
        return isNeedSign;
    }

    public void setIsNeedSign(Boolean isNeedSign) {
        this.isNeedSign = isNeedSign;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(String showEndTime) {
        this.showEndTime = showEndTime;
    }

    public String getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(String showStartTime) {
        this.showStartTime = showStartTime;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public Long getUpdatorID() {
        return updatorID;
    }

    public void setUpdatorID(Long updatorID) {
        this.updatorID = updatorID;
    }
}
