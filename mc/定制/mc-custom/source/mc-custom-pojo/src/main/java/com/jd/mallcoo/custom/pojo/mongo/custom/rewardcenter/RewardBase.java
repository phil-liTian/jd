package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import org.springframework.data.mongodb.core.mapping.Field;

public class RewardBase {
    public RewardBase(){
        hasReward=false;
    }
    @Field("HasReward")
    private Boolean hasReward;

    public Boolean getHasReward() {
        return hasReward;
    }

    public void setHasReward(Boolean hasReward) {
        this.hasReward = hasReward;
    }
}
