package com.jd.mallcoo.custom.contract.dto.rewardcenter;


import java.util.List;
import java.util.stream.Collectors;

public class CouponReward extends RewardBase {
    /**
     * 投放渠道id
     */
    private Long putChannelId;
    /**
     * 发放渠道id
     */
    private Long grantChannelId;
    private List<CouponInformationModel> couponInfoModels;

    public Long getPutChannelId() {
        return putChannelId;
    }

    public Long getGrantChannelId() {
        return grantChannelId;
    }

    public void setGrantChannelId(Long grantChannelId) {
        this.grantChannelId = grantChannelId;
    }

    public void setPutChannelId(Long putChannelId) {
        this.putChannelId = putChannelId;
    }

    public List<CouponInformationModel> getCouponInfoModels() {
        return couponInfoModels;
    }

    public void setCouponInfoModels(List<CouponInformationModel> couponInfoModels) {
        this.couponInfoModels = couponInfoModels;
    }

    @Override
    protected String Description() {
        return couponInfoModels.stream().map(x -> String.format("%s:%d张", x.getCouponName(), x.getRewardCount())).collect(Collectors.joining(","));
    }

}
