package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 绿色消费配置
 */
public class SpendConfig extends ActiveBase {
    /**
     * 赠送积分倍数
     */
    @Field("Multiple")
    private Integer multiple;
    /**
     * 积分奖励上限
     */
    @Field("RewardLimit")
    private Long rewardLimit;

    /**
     * 消费累计次数
     */
    @Field("SpendTimes")
    private Integer spendTimes;
    /**
     * 消费累计次数奖励id
     */
    @Field("SpendTimesRewardId")
    private Long spendTimesRewardId;

    /**
     * 活动商户
     */
    @Field("ShopIds")
    private List<ShopInfo> shopIds;

    /**
     * 品牌跳转链接
     */
    @Field("BrandLinkUrl")
    private LinkConfig brandLinkUrl;

    public Integer getMultiple() {
        return multiple;
    }

    public void setMultiple(Integer multiple) {
        this.multiple = multiple;
    }

    public Long getRewardLimit() {
        return rewardLimit;
    }

    public void setRewardLimit(Long rewardLimit) {
        this.rewardLimit = rewardLimit;
    }

    public Integer getSpendTimes() {
        return spendTimes;
    }

    public void setSpendTimes(Integer spendTimes) {
        this.spendTimes = spendTimes;
    }

    public Long getSpendTimesRewardId() {
        return spendTimesRewardId;
    }

    public void setSpendTimesRewardId(Long spendTimesRewardId) {
        this.spendTimesRewardId = spendTimesRewardId;
    }

    public List<ShopInfo> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<ShopInfo> shopIds) {
        this.shopIds = shopIds;
    }

    public LinkConfig getBrandLinkUrl() {
        return brandLinkUrl;
    }

    public void setBrandLinkUrl(LinkConfig brandLinkUrl) {
        this.brandLinkUrl = brandLinkUrl;
    }
}
