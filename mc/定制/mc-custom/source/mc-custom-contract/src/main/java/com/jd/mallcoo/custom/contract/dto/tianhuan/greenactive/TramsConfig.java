package com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive;

import com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig;

public class TramsConfig extends ActiveBase {
    /**
     * 奖励id
     */

    private Long rewardId;

    private RewardConfig rewardConfig;
    /**
     * 奖励限制次数
     */
    
    private Integer rewardLimit;
    private Integer rewardTotal;

    public Integer getRewardTotal() {
        return rewardTotal;
    }

    public void setRewardTotal(Integer rewardTotal) {
        this.rewardTotal = rewardTotal;
    }

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    public RewardConfig getRewardConfig() {
        return rewardConfig;
    }

    public void setRewardConfig(RewardConfig rewardConfig) {
        this.rewardConfig = rewardConfig;
    }

    public Integer getRewardLimit() {
        return rewardLimit;
    }

    public void setRewardLimit(Integer rewardLimit) {
        this.rewardLimit = rewardLimit;
    }
}
