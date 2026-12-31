package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import org.springframework.data.mongodb.core.mapping.Field;

public class TramsConfig extends ActiveBase {
    /**
     * 奖励id
     */
    @Field("RewardId")
    private Long rewardId;
    /**
     * 奖励限制次数
     */
    @Field("RewardLimit")
    private Integer rewardLimit;

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    public Integer getRewardLimit() {
        return rewardLimit;
    }

    public void setRewardLimit(Integer rewardLimit) {
        this.rewardLimit = rewardLimit;
    }
}
