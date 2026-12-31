package com.jd.mallcoo.custom.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class RewardConfig extends BaseDto {
    /**
     * 配置id
     */
    
    private Long configId;
    /**
     * 配置id
     */
    
    private String configName;
//    /**
//     * 每个用户限制领取次数
//     */
//    
//    private Integer rewardLimitTimes;

    /**
     * 积分奖励
     */
    
    private PointReward pointReward;

    /**
     * 券奖励
     */
    
    private CouponReward couponReward;

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public PointReward getPointReward() {
        return pointReward;
    }

    public void setPointReward(PointReward pointReward) {
        this.pointReward = pointReward;
    }

    public CouponReward getCouponReward() {
        return couponReward;
    }

    public void setCouponReward(CouponReward couponReward) {
        this.couponReward = couponReward;
    }
}
