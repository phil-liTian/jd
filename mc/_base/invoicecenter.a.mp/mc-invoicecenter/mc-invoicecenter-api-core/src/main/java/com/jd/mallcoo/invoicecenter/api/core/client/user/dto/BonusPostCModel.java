package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

public class BonusPostCModel {

    //
    // 摘要:
    //     历史总积分(异步加积分该值无效)
    public Double TotalBonus;

    //
    // 摘要:
    //     当前可用积分(异步加积分该值无效)
    public Double Bonus;

    //
    // 摘要:
    //     本次获取积分
    public Double GetBonus;

    //
    // 摘要:
    //     基础消费积分
    public Double BasicConsumeBonus;
    //
    // 摘要:
    //     券奖励内容
    public String CouponRewardTitle;

    //
    // 摘要:
    //     券规则ID
    public Long CouponRuleID;

    //
    // 摘要:
    //     抽奖奖励内容
    public String LotteryRewardTitle;

    //
    // 摘要:
    //     抽奖奖励次数
    public Integer LotteryCount;

    //
    // 摘要:
    //     抽奖ID
    public Long LotteryID;

    public Double Park_Amount;
    public Double Park_Bonus;

    public Double Park_CurrentBonus;

    public Double Park_SurplusAmount;
    //
    // 摘要:
    //     描述信息
    public String Desc;
    //
    // 摘要:
    //     奖励类型
    public Integer RewardType;

    //
    // 摘要:
    //     业务单号
    public String TranID;

    //
    // 摘要:
    //     券投放ID
    public Long PutInID;

    //
    // 摘要:
    //     第三个CRM系统，是否拍照积分只使用审批功能
    public Boolean IsOnlyMark;

    //
    // 摘要:
    //     是否第三个CRM系统
    public Boolean IsThirdCRM;

    //
    // 摘要:
    //     是否发生升级
    public Boolean IsUp;

    //
    // 摘要:
    //     升级之前卡等级
    public String CardTypeBefore;
    //
    // 摘要:
    //     升级之后卡等级
    public String CardTypeAfter;

    //
    // 摘要:
    //     提示信息
    public String Message;

    //
    // 摘要:
    //     会员卡当前卡等级ID(积分前会员等级)
    public Long CardTypeID;
}
