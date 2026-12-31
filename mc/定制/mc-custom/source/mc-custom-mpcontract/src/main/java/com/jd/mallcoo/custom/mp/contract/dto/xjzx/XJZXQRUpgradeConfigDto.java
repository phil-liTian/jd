package com.jd.mallcoo.custom.mp.contract.dto.xjzx;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 新嘉中心 - 扫码升级活动配置DTO
 */
public class XJZXQRUpgradeConfigDto {

    @JsonProperty("Id")
    private long id;

    @JsonProperty("MallID")
    private long mallID;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    @JsonProperty("TargetCardTypeId")
    private Long targetCardTypeId;

    @JsonProperty("TargetCardTypeName")
    private String targetCardTypeName;

    @JsonProperty("TargetCardTypeLevel")
    private Integer targetCardTypeLevel;

    @JsonProperty("ExportedNum")
    private int exportedNum;

    @JsonProperty("Status")
    private int status;

    /**
     * 赠送积分值（扫码成功后赠送的积分数量；为空或0表示不赠送）
     */
    @JsonProperty("PointValue")
    private Integer pointValue;

    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @JsonProperty("Creator")
    private String creator;

    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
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

    public Long getTargetCardTypeId() {
        return targetCardTypeId;
    }

    public void setTargetCardTypeId(Long targetCardTypeId) {
        this.targetCardTypeId = targetCardTypeId;
    }

    public String getTargetCardTypeName() {
        return targetCardTypeName;
    }

    public void setTargetCardTypeName(String targetCardTypeName) {
        this.targetCardTypeName = targetCardTypeName;
    }

    public Integer getTargetCardTypeLevel() {
        return targetCardTypeLevel;
    }

    public void setTargetCardTypeLevel(Integer targetCardTypeLevel) {
        this.targetCardTypeLevel = targetCardTypeLevel;
    }

    public int getExportedNum() {
        return exportedNum;
    }

    public void setExportedNum(int exportedNum) {
        this.exportedNum = exportedNum;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}