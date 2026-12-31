package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;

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
        return couponInfoModels.stream().map(x -> {
            if(x.getLimit()==null||x.getLimit()==0){
                return String.format("%s:%d张", x.getCouponName(), x.getRewardCount());
            }
            return String.format("%s:%d张,每人限制%d张", x.getCouponName(), x.getRewardCount(),x.getLimit());
        }).collect(Collectors.joining(","));
    }

    @Override
    public String validate() {
        if (getHasReward()) {
            if (putChannelId == null) {
                return "投放渠道不能为空";
            }
            if (grantChannelId == null) {
                return "发放渠道不能为空";
            }
            if ((couponInfoModels == null || couponInfoModels.isEmpty())) {
                return "奖励券信息错误";
            }
        }
        return super.validate();
    }
}
