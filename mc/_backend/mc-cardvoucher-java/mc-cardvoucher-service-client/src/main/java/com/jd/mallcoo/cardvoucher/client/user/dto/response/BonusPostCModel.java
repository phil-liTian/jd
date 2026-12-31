package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import lombok.Data;

@Data
public class BonusPostCModel {

    /**
     * 历史总积分(异步加积分该值无效)
     */
    private Double totalBonus;

    /**
     * 当前可用积分(异步加积分该值无效)
     */
    private Double bonus;

    /**
     * 本次获取积分
     */
    private Double getBonus;

    /**
     * 基础消费积分
     */
    private Double basicConsumeBonus;

    /**
     * 券奖励内容
     */
    private String couponRewardTitle;

    /**
     * 券规则ID
     */
    private Long couponRuleID;

    /**
     * 抽奖奖励内容
     */
    private String lotteryRewardTitle;

    /**
     * 抽奖奖励次数
     */
    private Integer lotteryCount;

    /**
     * 抽奖ID
     */
    private Long lotteryID;

    /**
     * 抽奖机会版本：2-新版2.0
     */
    private Integer lotteryVersion;

    /**
     * 抽奖地址
     */
    private String lotteryUrl;

    /**
     * 停车金额
     */
    private Double parkAmount;

    /**
     * 停车积分
     */
    private Double parkBonus;

    /**
     * 停车当前积分
     */
    private Double parkCurrentBonus;

    /**
     * 停车剩余金额
     */
    private Double parkSurplusAmount;

    /**
     * 描述信息
     */
    private String desc;

    /**
     * 奖励类型
     */
    private Integer rewardType;

    /**
     * 业务单号
     */
    private String tranID;

    /**
     * 券投放ID
     */
    private Long putInID;

    /**
     * 第三个CRM系统，是否拍照积分只使用审批功能
     */
    private Boolean isOnlyMark;

    /**
     * 是否第三个CRM系统
     */
    private Boolean isThirdCRM;

    /**
     * 是否发生升级
     */
    private Boolean isUp;

    /**
     * 升级之前卡等级
     */
    private String cardTypeBefore;

    /**
     * 升级之后卡等级
     */
    private String cardTypeAfter;

    /**
     * 提示信息
     */
    private String message;

    /**
     * 会员卡当前卡等级ID(积分前会员等级)
     */
    private Long cardTypeID;
}
