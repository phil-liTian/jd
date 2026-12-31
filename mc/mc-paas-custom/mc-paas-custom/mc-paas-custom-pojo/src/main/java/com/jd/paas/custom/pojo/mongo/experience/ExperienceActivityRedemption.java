package com.jd.paas.custom.pojo.mongo.experience;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * 体验活动兑换码映射实体类
 */
@Document(collection = "ExperienceActivityRedemption")
public class ExperienceActivityRedemption extends BaseEntity {

    /**
     * 活动id
     */
    private long activityId;

    /**
     * 活动名称
     */
    private String activityName;

    /**
     * 兑换id
     */
    private long redemptionId;

    /**
     * 兑换码
     */
    private String redemptionCode;

    /**
     * 状态：0-未占用，1-已占用，2-已导出，3-已使用，4-已作废
     */
    private int status;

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

    public long getRedemptionId() {
        return redemptionId;
    }

    public void setRedemptionId(long redemptionId) {
        this.redemptionId = redemptionId;
    }

    public String getRedemptionCode() {
        return redemptionCode;
    }

    public void setRedemptionCode(String redemptionCode) {
        this.redemptionCode = redemptionCode;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}