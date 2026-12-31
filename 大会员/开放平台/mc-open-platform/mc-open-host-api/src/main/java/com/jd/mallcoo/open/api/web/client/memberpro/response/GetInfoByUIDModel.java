package com.jd.mallcoo.open.api.web.client.memberpro.response;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户付费会员信息模型
 */
@Data
public class GetInfoByUIDModel {
    /**
     * 用户手机号
     */
    private String mobile;

    /**
     * 身份证号
     */
    private String idNumber;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 生效时间
     */
    private LocalDateTime enableTime;

    /**
     * 到期时间
     */
    private LocalDateTime expireTime;

    /**
     * 首次购买时间
     */
    private LocalDateTime firstBuyTime;

    /**
     * 付费会员状态 (0: Never, 1: Active, 2: Expired, 3: Frozen)
     */
    private Integer memberPlusStatus;

    /**
     * 当前卡级ID
     */
    private Long cardLevelID;

    /**
     * 当前卡级名称
     */
    private String cardLevelName;

    /**
     * 一年预计可省金额
     */
    private Double estSavedMoney;

    /**
     * 卡样图片
     */
    private String photo;

    /**
     * 当前生效中周期的开始时间
     */
    private LocalDateTime currentPeriodEnableTime;

    /**
     * 当前生效中周期的结束时间
     */
    private LocalDateTime currentPeriodExpireTime;
}