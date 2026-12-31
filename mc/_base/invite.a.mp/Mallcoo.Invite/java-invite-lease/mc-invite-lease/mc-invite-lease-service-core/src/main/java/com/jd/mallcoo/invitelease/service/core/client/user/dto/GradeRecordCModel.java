package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GradeRecordCModel {
    //
    // 摘要:
    //     卡号 （会员卡卡号）
    public String CardNo ;

    //
    // 摘要:
    //     用户ID
    public long UserID ;

    //
    // 摘要:
    //     会员卡ID
    public long MallCardID ;

    //
    // 摘要:
    //     消费积分ID
    public long ConsumeBonusID ;

    //
    // 摘要:
    //     手机号
    public String Mobile ;

    //
    // 摘要:
    //     升降级类型
    public Integer GradeType;

    //
    // 摘要:
    //     会员卡等级名称(调整后)
    public String TitleAfter ;

    //
    // 摘要:
    //     会员卡等级ID（调整后）
    public long CardTypeAfterID;

    //
    // 摘要:
    //     会员卡等级名称（调整前）
    public String TitleBefore;

    //
    // 摘要:
    //     会员卡等级ID（调整前）
    public long CardTypeBeforeID ;

    //
    // 摘要:
    //     是否手动调整
    public Boolean IsHandadjustment ;

    //
    // 摘要:
    //     升级后积分值
    public double Bonus ;

    //
    // 摘要:
    //     升降级时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime CreateTime ;

    //
    // 摘要:
    //     备注
    public String Remark ;

    //
    // 摘要:
    //     升降级规则ID
    public Long GradeChangeRuleID ;

    //
    // 摘要:
    //     升降级变更类型
    public Integer GradeChangeType;
}
