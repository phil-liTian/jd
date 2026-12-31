package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveRewardConfigRequest extends IdRequest {

    private Long configId;

    private String configName;

//    /**
//     * 每个用户领取次数限制
//     */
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

        if (configId == null) {
            configId = 0L;
        }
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

//    public Integer getRewardLimitTimes() {
//        return rewardLimitTimes;
//    }
//
//    public void setRewardLimitTimes(Integer rewardLimitTimes) {
//        this.rewardLimitTimes = rewardLimitTimes;
//    }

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

    @Override
    public String validate() {
//        if (rewardLimitTimes <= 0) {
//            return "单用户奖励次数限制不能为空";
//        }
        String msg = pointReward.validate();
        if (!StrUtil.isEmpty(msg)) {
            return msg;
        }
        msg = couponReward.validate();
        if (!StrUtil.isEmpty(msg)) {
            return msg;
        }
        return super.validate();
    }
}
