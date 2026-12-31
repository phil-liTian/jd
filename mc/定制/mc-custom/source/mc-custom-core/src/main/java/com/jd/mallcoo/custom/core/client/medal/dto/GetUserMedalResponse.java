package com.jd.mallcoo.custom.core.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 获取用户勋章详情响应
 */
public class GetUserMedalResponse {

    /**
     * 过期时间
     */
    @ApiModelProperty("过期时间")
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("expireDateTime")
    private LocalDateTime expireDateTime;

    /**
     * 授予时间
     */
    @ApiModelProperty("授予时间")
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("grantTime")
    private LocalDateTime grantTime;

    /**
     * 限制数量
     */
    @ApiModelProperty("限制数量")
    @JsonProperty("limitCount")
    private int limitCount;

    /**
     * 勋章描述
     */
    @ApiModelProperty("勋章描述")
    @JsonProperty("medalDesc")
    private String medalDesc;

    /**
     * 勋章ID
     */
    @ApiModelProperty("勋章ID")
    @JsonProperty("medalID")
    private long medalID;

    /**
     * 勋章等级
     */
    @ApiModelProperty("勋章等级")
    @JsonProperty("medalLevel")
    private int medalLevel;

    /**
     * 勋章名称
     */
    @ApiModelProperty("勋章名称")
    @JsonProperty("medalName")
    private String medalName;

    /**
     * 勋章类型
     */
    @ApiModelProperty("勋章类型")
    @JsonProperty("medalType")
    private int medalType;

    /**
     * 任务描述
     */
    @ApiModelProperty("任务描述")
    @JsonProperty("missionDesc")
    private String missionDesc;

    /**
     * 任务ID
     */
    @ApiModelProperty("任务ID")
    @JsonProperty("missionID")
    private long missionID;

    /**
     * 任务名称
     */
    @ApiModelProperty("任务名称")
    @JsonProperty("missionName")
    private String missionName;

    /**
     * 任务状态
     */
    @ApiModelProperty("任务状态")
    @JsonProperty("missionStatus")
    private int missionStatus;

    /**
     * 任务URL
     */
    @ApiModelProperty("任务URL")
    @JsonProperty("missionUrl")
    private String missionUrl;

    /**
     * 照片
     */
    @ApiModelProperty("照片")
    @JsonProperty("photo")
    private String photo;

    /**
     * 进度数量
     */
    @ApiModelProperty("进度数量")
    @JsonProperty("progressCount")
    private int progressCount;

    /**
     * 是否显示进度
     */
    @ApiModelProperty("是否显示进度")
    @JsonProperty("showProgress")
    private boolean showProgress;

    /**
     * 来源
     */
    @ApiModelProperty("来源")
    @JsonProperty("source")
    private int source;

    /**
     * 类型
     */
    @ApiModelProperty("类型")
    @JsonProperty("type")
    private int type;

    /**
     * 单位类型
     */
    @ApiModelProperty("单位类型")
    @JsonProperty("unitType")
    private int unitType;

    public LocalDateTime getExpireDateTime() {
        return expireDateTime;
    }

    public void setExpireDateTime(LocalDateTime expireDateTime) {
        this.expireDateTime = expireDateTime;
    }

    public LocalDateTime getGrantTime() {
        return grantTime;
    }

    public void setGrantTime(LocalDateTime grantTime) {
        this.grantTime = grantTime;
    }

    public int getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(int limitCount) {
        this.limitCount = limitCount;
    }

    public String getMedalDesc() {
        return medalDesc;
    }

    public void setMedalDesc(String medalDesc) {
        this.medalDesc = medalDesc;
    }

    public long getMedalID() {
        return medalID;
    }

    public void setMedalID(long medalID) {
        this.medalID = medalID;
    }

    public int getMedalLevel() {
        return medalLevel;
    }

    public void setMedalLevel(int medalLevel) {
        this.medalLevel = medalLevel;
    }

    public String getMedalName() {
        return medalName;
    }

    public void setMedalName(String medalName) {
        this.medalName = medalName;
    }

    public int getMedalType() {
        return medalType;
    }

    public void setMedalType(int medalType) {
        this.medalType = medalType;
    }

    public String getMissionDesc() {
        return missionDesc;
    }

    public void setMissionDesc(String missionDesc) {
        this.missionDesc = missionDesc;
    }

    public long getMissionID() {
        return missionID;
    }

    public void setMissionID(long missionID) {
        this.missionID = missionID;
    }

    public String getMissionName() {
        return missionName;
    }

    public void setMissionName(String missionName) {
        this.missionName = missionName;
    }

    public int getMissionStatus() {
        return missionStatus;
    }

    public void setMissionStatus(int missionStatus) {
        this.missionStatus = missionStatus;
    }

    public String getMissionUrl() {
        return missionUrl;
    }

    public void setMissionUrl(String missionUrl) {
        this.missionUrl = missionUrl;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public int getProgressCount() {
        return progressCount;
    }

    public void setProgressCount(int progressCount) {
        this.progressCount = progressCount;
    }

    public boolean isShowProgress() {
        return showProgress;
    }

    public void setShowProgress(boolean showProgress) {
        this.showProgress = showProgress;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getUnitType() {
        return unitType;
    }

    public void setUnitType(int unitType) {
        this.unitType = unitType;
    }
}