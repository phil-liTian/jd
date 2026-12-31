package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

public class CouponReward extends RewardBase {
    public CouponReward(){
        putChannelId=0L;
        grantChannelId=0L;
        couponInfoModels=new ArrayList<>();
    }

    /**
     * 投放渠道id
     */
    @Field("PutChannelId")
    private Long putChannelId;
    /**
     * 发放渠道id
     */
    @Field("GrantChannelId")
    private Long grantChannelId;
    @Field("CouponInfoModels")
    private List<CouponInfoModel> couponInfoModels;

    public Long getPutChannelId() {
        return putChannelId;
    }

    public void setPutChannelId(Long putChannelId) {
        this.putChannelId = putChannelId;
    }

    public Long getGrantChannelId() {
        return grantChannelId;
    }

    public void setGrantChannelId(Long grantChannelId) {
        this.grantChannelId = grantChannelId;
    }

    public List<CouponInfoModel> getCouponInfoModels() {
        return couponInfoModels;
    }

    public void setCouponInfoModels(List<CouponInfoModel> couponInfoModels) {
        this.couponInfoModels = couponInfoModels;
    }
}
