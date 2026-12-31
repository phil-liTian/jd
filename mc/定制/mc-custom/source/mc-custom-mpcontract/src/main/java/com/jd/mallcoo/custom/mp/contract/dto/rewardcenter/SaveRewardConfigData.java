package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

public class SaveRewardConfigData extends BaseDto {
    private Long configId;

    private String configName;

    /**
     * 每个用户领取次数限制
     */
    private Integer rewardLimitTimes;
    /**
     * 积分奖励
     */
    private PointReward pointReward;
    /**
     * 券奖励
     */
    private CouponReward couponReward;

    public String getRewardDescription() {
        List<String> temp = new ArrayList<>() {{
            add(pointReward.getHasReward()?String.format("【%s】",pointReward.getDescription()):"");
            add(couponReward.getHasReward()?String.format("【%s】",couponReward.getDescription()):"");
        }};
        return temp.stream().filter(x-> !StrUtil.isEmpty(x)).collect(Collectors.joining("、"));
    }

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

    public Integer getRewardLimitTimes() {
        return rewardLimitTimes;
    }

    public void setRewardLimitTimes(Integer rewardLimitTimes) {
        this.rewardLimitTimes = rewardLimitTimes;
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
