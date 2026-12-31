package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.enums.SyncStateEnum;

import java.math.BigDecimal;

/**
 * @author zzc
 */
public class ReturnConsumeBonusModel {
    /**
     * 积分异步处理状态
     */
    public SyncStateEnum bonusSyncState;
    /**
     * 积分差值
     */
    public BigDecimal bonusDifference;
    /**
     * 扣除消费积分
     */
    public BigDecimal consumeBonus;
    /**
     * 实际扣除积分
     */
    public BigDecimal realBonus;
    /**
     * 退积分异常提示
     */
    public String bonusErrMsg;

    public ReturnConsumeBonusModel() {
        bonusSyncState = SyncStateEnum.SUCCESS;
        bonusDifference = BigDecimal.ZERO;
    }
}
