package com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive;



import com.jd.mallcoo.custom.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.contract.dto.comm.LinkConfig;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig;

import java.util.List;

/**
 * 绿色消费配置
 */
public class SpendConfig extends ActiveBase {
    /**
     * 赠送积分倍数
     */
    
    private Integer multiple;
    /**
     * 多倍积分奖励id
     */

    private Long rewardLimit;

    /**
     * 消费累计次数
     */
    
    private Integer spendTimes;
    /**
     * 消费累计次数奖励id
     */
    
    private RewardConfig rewardConfig;
    private Double rewardTotalBonus;

    private Long spendTimesRewardId;

    /**
     * 活动商户
     */
    
    private List<ShopInfoDto> shopIds;

    private LinkConfig brandLinkUrl;

    public Double getRewardTotalBonus() {
        return rewardTotalBonus;
    }

    public void setRewardTotalBonus(Double rewardTotalBonus) {
        this.rewardTotalBonus = rewardTotalBonus;
    }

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

    public RewardConfig getRewardConfig() {
        return rewardConfig;
    }

    public void setRewardConfig(RewardConfig rewardConfig) {
        this.rewardConfig = rewardConfig;
    }

    public List<ShopInfoDto> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<ShopInfoDto> shopIds) {
        this.shopIds = shopIds;
    }

    public Long getSpendTimesRewardId() {
        return spendTimesRewardId;
    }

    public void setSpendTimesRewardId(Long spendTimesRewardId) {
        this.spendTimesRewardId = spendTimesRewardId;
    }

    public LinkConfig getBrandLinkUrl() {
        return brandLinkUrl;
    }

    public void setBrandLinkUrl(LinkConfig brandLinkUrl) {
        this.brandLinkUrl = brandLinkUrl;
    }
}
