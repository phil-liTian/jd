package com.jd.mallcoo.custom.contract.dto.rewardcenter;


public class RewardBase {

    private Boolean hasReward;

    public Boolean getHasReward() {
        return hasReward;
    }

    public void setHasReward(Boolean hasReward) {
        this.hasReward = hasReward;
    }


    public String getDescription() {
        if (hasReward) {
            return Description();
        }
        return null;
    }

    protected String Description() {
        return null;
    }
}
