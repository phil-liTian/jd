package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public class ActivityPutDto {

    @JsonProperty("Id")
    private long id;

    /**
     * 券名称
     */
    @JsonProperty("ActivityId")
    private  long activityId;
    /**
     * 券名称
     */
    @JsonProperty("ActivityName")
    private  String activityName;
    /**
     * 券批次 ID
     */
    @JsonProperty("ActivityThirdId")
    private  String activityThirdId;

    /**
     * 券批次 ID
     */
    @JsonProperty("ActivityRank")
    private  long activityRank;

    /**
     * 状态
     */
    @JsonProperty("ActivityStatus")
    private  int activityStatus;

    /**
     * 总库存
     */
    @JsonProperty("StockCount")
    private  long  stockCount;

    /**
     * 可用库存
     */
    @JsonProperty("UsableCount")
    private  long  usableCount;

    /**
     * 状态
     */
    @JsonProperty("ActivityStatusName")
    private  String activityStatusName;

    /**
     * 记录创建者id
     */
    @JsonProperty("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getActivityStatusName() {
        if (this.activityStatus == ActivityStatusEnum.NORMAL.getCode()) {
            return "上架";
        } else if (this.activityStatus == ActivityStatusEnum.FREEZE.getCode()) {
            return "下架";
        } else {
            return "";
        }
    }

    public long getActivityRank() {
        return activityRank;
    }

    public void setActivityRank(long activityRank) {
        this.activityRank = activityRank;
    }

    public int getActivityStatus() {
        return activityStatus;
    }

    public void setActivityStatus(int activityStatus) {
        this.activityStatus = activityStatus;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getActivityThirdId() {
        return activityThirdId;
    }

    public void setActivityThirdId(String activityThirdId) {
        this.activityThirdId = activityThirdId;
    }

    public long getStockCount() {
        return stockCount;
    }

    public void setStockCount(long stockCount) {
        this.stockCount = stockCount;
    }

    public long getUsableCount() {
        return usableCount;
    }

    public void setUsableCount(long usableCount) {
        this.usableCount = usableCount;
    }
}
