package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-08-15
 */
@Document(collection = "THNationalActivityPut")
public class NationalActivityPut extends BaseMallIdEntity {
    /**
     * 活动Id
     */
    @Field("ActivityId")
    private  long activityId;
    //region 冗余券的信息
    /**
     * 活动名称
     */
    @Field("ActivityName")
    private  String activityName;

    /**
     *活动状态
     */
    @Field("ActivityStatus")
    private  int activityStatus;

    /**
     * 权重
     */
    @Field("ActivityRank")
    private  long activityRank;

    /**
     * 前端是否显示
     */
    @Field("ActivityIsShow")
    private  boolean activityHasShow;
    //endregion

    /**
     * 分类id
     */
    @Field("CategoryId")
    private  long categoryId;

    /**
     * 状态
     */
    @Field("Status")
    private  int  status;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public int getActivityStatus() {
        return activityStatus;
    }

    public void setActivityStatus(int activityStatus) {
        this.activityStatus = activityStatus;
    }

    public long getActivityRank() {
        return activityRank;
    }

    public void setActivityRank(long activityRank) {
        this.activityRank = activityRank;
    }

    public boolean isActivityHasShow() {
        return activityHasShow;
    }

    public void setActivityHasShow(boolean activityHasShow) {
        this.activityHasShow = activityHasShow;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }
}
