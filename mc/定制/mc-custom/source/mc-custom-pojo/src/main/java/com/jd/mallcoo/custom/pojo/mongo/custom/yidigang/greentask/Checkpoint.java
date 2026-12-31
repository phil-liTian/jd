package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import org.springframework.data.mongodb.core.mapping.Field;

public class Checkpoint {
    /**
     * 打卡点位奖励的绿意值
     */
    @Field("GreenValue")
    private Integer greenValue;
    /**
     * 点位名称
     */
    @Field("PointName")
    private String pointName;
    /**
     * 点位id
     */
    @Field("PointId")
    private String pointId;
    /**
     * 奖励id
     */
    @Field("RewardId")
    private Long rewardId;

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    public Integer getGreenValue() {
        if(greenValue==null){
            greenValue=0;
        }
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }
}
