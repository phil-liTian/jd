package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;

public class TramsConfig extends ActiveBase {
    /**
     * 奖励id
     */

    private Long rewardId;
    /**
     * 奖励限制次数
     */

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

    @Override
    protected String validateV2() {
        if (rewardId == null || rewardId <= 0) {
            return "奖励不能为空";
        }
        if (rewardLimit == null || rewardLimit <= 0) {
            return "奖励限制不能为空";
        }
        return super.validateV2();
    }
}
