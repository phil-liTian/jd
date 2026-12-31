package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;



import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfo;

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
     * 多倍积分奖励上限
     */

    private Long rewardLimit;

    /**
     * 消费累计次数
     */

    private Integer spendTimes;
    /**
     * 消费累计次数奖励id
     */

    private Long spendTimesRewardId;

    /**
     * 活动商户
     */

    private List<ShopInfo> shopIds;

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

    @Override
    public String validateV2() {
        if (shopIds == null || shopIds.isEmpty()) {
            return "请选择商户";
        }
        if (brandLinkUrl == null || !StrUtil.isBlank(brandLinkUrl.validate())) {
            return "品牌跳转不能为空";
        }
        if (multiple == null || multiple < 1) {
            return "赠送积分倍数不能小于1";
        }
        if (rewardLimit == null || rewardLimit <= 0) {
            return "多倍积分上限错误";
        }
        if (spendTimes == null || spendTimes <= 0) {
            return "累计消费次数错误";
        }
        if (spendTimesRewardId == null || spendTimesRewardId <= 0) {
            return "累计消费奖励配置错误";
        }
        return super.validateV2();
    }
}
