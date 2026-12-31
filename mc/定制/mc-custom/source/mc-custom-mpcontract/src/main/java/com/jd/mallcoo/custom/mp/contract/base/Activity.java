package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

public class Activity {
    @JsonProperty("EndTime")
    private String endTime;
    @JsonProperty("ID")
    private Long iD;
    @JsonProperty("IsNeedSign")
    private Boolean isNeedSign;
    @JsonProperty("Name")
    private String name;
    @JsonProperty("ShowEndTime")
    private String showEndTime;
    @JsonProperty("ShowStartTime")
    private String showStartTime;
    @JsonProperty("StartTime")
    private String startTime;
    @JsonProperty("Status")
    private Integer status;
    @JsonProperty("UpdateTime")
    private String updateTime;
    @JsonProperty("Updator")
    private String updator;
    @JsonProperty("UpdatorID")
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

    public Boolean getNeedSign() {
        return isNeedSign;
    }

    public void setNeedSign(Boolean isNeedSign) {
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
