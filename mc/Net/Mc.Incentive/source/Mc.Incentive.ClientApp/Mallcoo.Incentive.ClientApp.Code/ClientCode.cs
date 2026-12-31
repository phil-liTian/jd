using System.ComponentModel;

namespace Mc.Incentive.ClientApp.Code
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum ClientCode : int
    {
        #region 公用

        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 参数异常
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,

        /// <summary>
        /// 重复提交数据
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,

        /// <summary>
        /// 请填写完整信息
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,

        /// <summary>
        /// 配置错误
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,

        #endregion

        #region 满赠 (6001 - 7000)

        /// <summary>
        /// 已经领取过
        /// </summary>
        [Description("已经领取过")]
        AlreadyGet = 6001,

        /// <summary>
        /// 不满足领取条件
        /// </summary>
        [Description("不满足领取条件")]
        NotSatisfiedCondition = 6002,

        /// <summary>
        /// 已经达到领取上限
        /// </summary>
        [Description("已经达到领取上限")]
        GetUpperLimit = 6003,

        /// <summary>
        /// 活动已经结束
        /// </summary>
        [Description("活动已经结束")]
        ActivityEnd = 6004,

        /// <summary>
        /// 活动还未开始
        /// </summary>
        [Description("活动还未开始")]
        NotStart = 6005,

        /// <summary>
        /// 积分不足，无法参与当前满赠
        /// </summary>
        [Description("积分不足")]
        BonusNotEnough = 6006,

        /// <summary>
        /// 选择的小票中有部分已被使用
        /// </summary>
        [Description("选择的小票中有部分已被使用")]
        PartSmallTicketIsUse = 6007,

        /// <summary>
        /// 用户的会员卡等级ID为空
        /// </summary>
        [Description("用户的会员卡等级ID为空")]
        MallCardTypeIDIsNull = 6008,

        /// <summary>
        /// 用户的会员卡等级不满足该满赠规则的要求
        /// </summary>
        [Description("用户的会员卡等级不满足该满赠规则的要求")]
        MallCardTypeNotMeet = 6009,

        /// <summary>
        /// 用户选择的小票有问题
        /// </summary>
        [Description("用户选择的小票有问题")]
        SmallTicketError = 6010,

        /// <summary>
        /// 用户选择的小票的金额不满足满赠规则要求
        /// </summary>
        [Description("用户选择的小票的金额不满足满赠规则要求")]
        ConsumeAmountNotOK = 6011,

        /// <summary>
        /// 用户选择的小票的积分不满足满赠规则要求
        /// </summary>
        [Description("用户选择的小票的积分不满足满赠规则要求")]
        ConsumeScoreNotOK = 6012,

        /// <summary>
        /// 用户选择的小票的笔数不满足满赠规则要求
        /// </summary>
        [Description("用户选择的小票的笔数不满足满赠规则要求")]
        ConsumeNumberNotOK = 6013,

        /// <summary>
        /// 当前满赠基础规则只支持单笔，不能选择多笔消费小票记录
        /// </summary>
        [Description("当前满赠基础规则只支持单笔，不能选择多笔消费小票记录")]
        IncentiveRuleOnlyOneST = 6014,

        /// <summary>
        /// 当前满赠基础规则只支持单日小票，不能混合选择多天的消费小票记录
        /// </summary>
        [Description("当前满赠基础规则只支持单日小票，不能混合选择多天的消费小票记录")]
        IncentiveRuleOnlyDailyST = 6015,

        /// <summary>
        /// 超出当前满赠详细规则限定的每人每次领取份数
        /// </summary>
        [Description("超出当前满赠详细规则限定的每人每次领取份数")]
        PerPersonPerTimeOneError = 6016,

        ///// <summary>
        ///// 超过当前满赠详细规则规定的参与次数限制
        ///// </summary>
        //[Description("超过当前满赠详细规则规定的参与次数限制")]
        //JoinCountLimitError = 6017,

        /// <summary>
        /// 当前满赠详细规则已没有剩余参与名额（被抢光了）
        /// </summary>
        [Description("当前满赠详细规则已没有剩余参与名额（被抢光了）")]
        StoreOverJoinCountNone = 6018,

        /// <summary>
        /// 当前满赠详细规则的剩余参与名额不足（并非完全没有）
        /// </summary>
        [Description("当前满赠详细规则的剩余参与名额不足（并非完全没有）")]
        StoreOverJoinCountLack = 6019,

        /// <summary>
        /// 满赠还未正式开始
        /// </summary>
        [Description("满赠还未正式开始")]
        IncentiveNotBegin = 6020,

        /// <summary>
        /// 满赠已结束
        /// </summary>
        [Description("满赠已结束")]
        IncentiveIsEnd = 6021,

        /// <summary>
        /// 扣除库存失败
        /// </summary>
        [Description("扣除库存失败")]
        DeductStoreFail = 6022,

        /// <summary>
        /// 订单新增失败
        /// </summary>
        [Description("订单新增失败")]
        InsertOrderFail = 6023,

        /// <summary>
        /// 至少需要领取一份满赠（领取数量不能为0）
        /// </summary>
        [Description("至少需要领取一份满赠（领取数量不能为0）")]
        SendIARCountLteZero = 6024,

        /// <summary>
        /// 用户未选择小票消费记录
        /// </summary>
        [Description("请至少选择一张小票消费记录")]
        AtLeastOneSMT = 6025,

        /// <summary>
        /// 领取数量大于用户选择小票所能领取的最大数量
        /// </summary>
        [Description("抱歉，您选择的领取数量已超出所选小票的最大领取数量，请重新选择")]
        GtMaxCount = 6026,

        /// <summary>
        /// 已达参与次数上限
        /// </summary>
        [Description("已达参与次数上限")]
        JoinCountLimitSumError = 6027,

        /// <summary>
        /// 已达今日参与次数上限
        /// </summary>
        [Description("已达今日参与次数上限")]
        JoinCountLimitDayError = 6028,

        /// <summary>
        /// 赠品领取失败（重复提交数据、小于规定时间间隔等）
        /// </summary>
        [Description("赠品领取失败")]
        SendFail = 6029,
        
        #endregion
    }
}
