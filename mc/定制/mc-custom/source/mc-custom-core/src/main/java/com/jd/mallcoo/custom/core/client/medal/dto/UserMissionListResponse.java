package com.jd.mallcoo.custom.core.client.medal.dto;

public class UserMissionListResponse {
    /**
     * 任务完成时间
     */
    private String completeTime;
    private Long id;
    /**
     * 完成数上限
     */
    private Double limitCount;
    private Long mallID;
    /**
     * 任务ID
     */
    private Long missionID;
    /**
     * 任务名称
     */
    private String missionName;
    /**
     * 奖品领取备注
     */
    private String prizeReceiveRemark;
    /**
     * 奖品领取状态 0未领取，1已领取 2领取失败
     */
    private Integer prizeReceiveStatus;
    /**
     * 奖品类型
     * 1券
     * 2积分
     * 3抽奖机会
     * 4满赠机会
     * 5团购机会
     */
    private Integer prizeType;
    /**
     * 完成数
     */
    private Double progressCount;
    /**
     * 任务类型，1非进度型，2进度型
     */
    private Integer type;
    /**
     * 完成值类型，1次，2笔，3元
     */
    private Integer unitType;
    /**
     * 用户ID
     */
    private Long userID;

    public Integer getPrizeType() {
        return prizeType;
    }

    public void setPrizeType(Integer prizeType) {
        this.prizeType = prizeType;
    }

    public String getCompleteTime() {
        return completeTime;
    }

    public void setCompleteTime(String completeTime) {
        this.completeTime = completeTime;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Double getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Double limitCount) {
        this.limitCount = limitCount;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getMissionID() {
        return missionID;
    }

    public void setMissionID(Long missionID) {
        this.missionID = missionID;
    }

    public String getMissionName() {
        return missionName;
    }

    public void setMissionName(String missionName) {
        this.missionName = missionName;
    }

    public String getPrizeReceiveRemark() {
        return prizeReceiveRemark;
    }

    public void setPrizeReceiveRemark(String prizeReceiveRemark) {
        this.prizeReceiveRemark = prizeReceiveRemark;
    }

    public Integer getPrizeReceiveStatus() {
        return prizeReceiveStatus;
    }

    public void setPrizeReceiveStatus(Integer prizeReceiveStatus) {
        this.prizeReceiveStatus = prizeReceiveStatus;
    }

    public Double getProgressCount() {
        return progressCount;
    }

    public void setProgressCount(Double progressCount) {
        this.progressCount = progressCount;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getUnitType() {
        return unitType;
    }

    public void setUnitType(Integer unitType) {
        this.unitType = unitType;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }
}
