package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class RewardBase implements ICustomValidate {

    private Boolean hasReward;

    public Boolean getHasReward() {
        return hasReward;
    }

    public void setHasReward(Boolean hasReward) {
        this.hasReward = hasReward;
    }

    @Override
    public String validate() {
        if (hasReward == null) {
            hasReward = false;
        }
        return null;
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
