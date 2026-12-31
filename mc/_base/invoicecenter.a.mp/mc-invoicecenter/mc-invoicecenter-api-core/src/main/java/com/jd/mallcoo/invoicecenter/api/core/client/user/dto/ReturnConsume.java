package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

public class ReturnConsume {
    //
    // 摘要:
    //     整单异步处理状态
    public Integer SyncState;

    //
    // 摘要:
    //     单据异常提示
    public String ErrMsg;

    //
    // 摘要:
    //     当前处理的退单ID
    public Long CurrentReturnID;

    //
    // 摘要:
    //     积分异步处理状态
    public Integer BonusSyncState;

    //
    // 摘要:
    //     积分差值
    public Double BonusDifference;

    //
    // 摘要:
    //     退积分异常提示
    public String BonusErrMsg;

    //
    // 摘要:
    //     实际扣除积分
    public Double RealBonus;

    //
    // 摘要:
    //     扣除消费积分(应扣积分)
    public Double ComsumeBonus;
}
