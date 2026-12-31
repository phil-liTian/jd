package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2025/8/28
 */
public class UpdateBonusRequest extends BaseIdRequest {
    /**
     * 最低兑换值
     * 正数加，
     * 负数减
     */
    @JsonProperty("Bonus")
    private long bonus;

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }
}
