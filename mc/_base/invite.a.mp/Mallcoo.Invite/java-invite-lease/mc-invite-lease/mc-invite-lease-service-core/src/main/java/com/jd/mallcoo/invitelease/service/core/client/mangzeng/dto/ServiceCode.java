package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

/**
 * 接口客户端代码
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public enum ServiceCode {
    /**
     * 未知异常
     */
    Error(-1),
    
    /**
     * 失败
     */
    Fail(0),
    
    /**
     * 成功
     */
    Success(1),
    
    /**
     * 参数异常
     */
    ParamsError(2),
    
    /**
     * 重复提交数据
     */
    RepeatSubmit(3),
    
    /**
     * 请填写完整信息
     */
    MessageIsNotFull(4),
    
    /**
     * 配置错误
     */
    ConfigIsError(5),
    
    /**
     * 暂无数据
     */
    DataIsNull(6),
    
    /**
     * 数据异常，请联系开发人员
     */
    DataError(8),
    
    /**
     * 积分不足，无法参与当前满赠
     */
    BonusNotEnough(6006),
    
    /**
     * 选择的小票中有部分已被使用
     */
    PartSmallTicketIsUse(6007),
    
    /**
     * 用户的会员卡等级ID为空
     */
    MallCardTypeIDIsNull(6008),
    
    /**
     * 用户的会员卡等级不满足该满赠规则的要求
     */
    MallCardTypeNotMeet(6009),
    
    /**
     * 当前满赠基础规则只支持单笔，不能选择多笔消费小票记录
     */
    IncentiveRuleOnlyOneST(6014),
    
    /**
     * 当前满赠基础规则只支持单日小票，不能混合选择多天的消费小票记录
     */
    IncentiveRuleOnlyDailyST(6015),
    
    /**
     * 超出当前满赠详细规则限定的每人每次领取份数
     */
    PerPersonPerTimeOneError(6016),
    
    /**
     * 当前满赠详细规则已没有剩余参与名额（被抢光了）
     */
    StoreOverJoinCountNone(6018),
    
    /**
     * 当前满赠详细规则的剩余参与名额不足（并非完全没有）
     */
    StoreOverJoinCountLack(6019),
    
    /**
     * 满赠还未正式开始
     */
    IncentiveNotBegin(6020),
    
    /**
     * 满赠已结束
     */
    IncentiveIsEnd(6021),
    
    /**
     * 扣除库存失败
     */
    DeductStoreFail(6022),
    
    /**
     * 订单新增失败
     */
    InsertOrderFail(6023),
    
    /**
     * 至少需要领取一份满赠（领取数量不能为0）
     */
    SendIARCountLteZero(6024),
    
    /**
     * 用户未选择小票消费记录
     */
    AtLeastOneSMT(6025),
    
    /**
     * 领取数量大于用户选择小票所能领取的最大数量
     */
    GtMaxCount(6026),
    
    /**
     * 已达参与次数上限
     */
    JoinCountLimitSumError(6027),
    
    /**
     * 已达今日参与次数上限
     */
    JoinCountLimitDayError(6028),
    
    /**
     * 赠品领取失败（重复提交数据、小于规定时间间隔等）
     */
    SendFail(6029),
    
    /**
     * 你没有参与机会了
     */
    JoinLimitCountZeroError(6030);

    private final int value;

    ServiceCode(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}