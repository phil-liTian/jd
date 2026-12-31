package com.jd.mallcoo.mp.common.client.lottery.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;

/**
 * 抽奖基本信息模型
 * 对应 C#: LotteryBasicInfoModel
 */
@Data
@Accessors(chain = true)
public class LotteryBasicInfoModel {

    /**
     * 抽奖ID
     */
    private Long id;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 抽奖名称
     */
    private String name;

    /**
     * 抽奖类型
     */
    private Integer type;

    /**
     * 抽奖类型名称
     */
    private String typeStr;

    /**
     * 展示开始时间
     */
    private LocalDateTime displayTimeBegin;

    /**
     * 展示结束时间
     */
    private LocalDateTime displayTimeEnd;

    /**
     * 状态
     */
    private Integer status;

    /**
     * 状态名称
     */
    private String statusStr;

    /**
     * 描述
     */
    private String desc;

    /**
     * 协议
     */
    private String pact;

    /**
     * 是否每日清零
     */
    private Boolean dailyCleared;

    /**
     * URL
     */
    private String url;

    /**
     * URL类型
     */
    private Integer urlType;
}
