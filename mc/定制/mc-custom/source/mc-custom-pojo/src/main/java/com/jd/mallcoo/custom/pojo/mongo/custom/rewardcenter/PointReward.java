package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import org.springframework.data.mongodb.core.mapping.Field;

public class PointReward extends RewardBase {
    public PointReward(){
        point=0D;
    }

    /**
     * 奖励积分值
     */
    @Field("Point")
    private Double point;

    /**
     * 是否自定义积分值
     */
    @Field("CustomPoint")
    private Boolean customPoint;


    /**
     * 单个用户奖励积分上限
     */
    @Field("LimitPoint")
    private Double limitPoint;

    public Boolean getCustomPoint() {
        return customPoint;
    }

    public void setCustomPoint(Boolean customPoint) {
        this.customPoint = customPoint;
    }

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }

    public Double getLimitPoint() {
        return limitPoint;
    }

    public void setLimitPoint(Double limitPoint) {
        this.limitPoint = limitPoint;
    }
}
