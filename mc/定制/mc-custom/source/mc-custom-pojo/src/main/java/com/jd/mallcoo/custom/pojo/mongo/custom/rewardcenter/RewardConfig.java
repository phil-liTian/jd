package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
@Document(collection = "RewardConfig")
@AutoRepository
public class RewardConfig  extends BusinessLongEntity {
    public RewardConfig() {
        setCouponReward(new CouponReward());
        setPointReward(new PointReward());
    }
    /**
     * 配置id
     */
    @Field("ConfigId")
    private Long configId;
    /**
     * 配置id
     */
    @Field("ConfigName")
    private String configName;
//    /**
//     * 每个用户限制领取次数
//     */
//    @Field("RewardLimitTimes")
//    private Integer rewardLimitTimes;

    /**
     * 积分奖励
     */
    @Field("PointReward")
    private PointReward pointReward;

    /**
     * 券奖励
     */
    @Field("CouponReward")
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
}
