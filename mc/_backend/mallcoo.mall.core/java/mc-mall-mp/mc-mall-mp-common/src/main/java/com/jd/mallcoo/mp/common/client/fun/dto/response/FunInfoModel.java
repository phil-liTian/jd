package com.jd.mallcoo.mp.common.client.fun.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;

/**
 * 游戏/抽奖信息模型
 * 对应 C#: FunInfoModel
 * 字段名必须与 C# 一致（PascalCase），否则 RPC 反序列化失败
 */
@Data
@Accessors(chain = true)
public class FunInfoModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 游戏类型ID
     */
    @JsonProperty("LotteryType")
    private Integer lotteryType;

    /**
     * 游戏类型名称
     */
    @JsonProperty("LotteryTypeName")
    private String lotteryTypeName;

    /**
     * 活动ID
     */
    @JsonProperty("LotteryID")
    private Long lotteryID;

    /**
     * 活动名称
     */
    @JsonProperty("LotteryName")
    private String lotteryName;

    /**
     * 活动开始时间
     */
    @JsonProperty("LotteryStartTime")
    private LocalDateTime lotteryStartTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("LotteryEndTime")
    private LocalDateTime lotteryEndTime;

    /**
     * 抽奖说明（活动说明）
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 抽奖协议（游戏规则说明）
     */
    @JsonProperty("Pact")
    private String pact;

    /**
     * 是否机会次日清零
     */
    @JsonProperty("IsDailyCleared")
    private Boolean dailyCleared;

    /**
     * 游戏地址
     */
    @JsonProperty("Url")
    private String url;

    /**
     * 1|小程序 2|H5
     */
    @JsonProperty("UrlType")
    private Integer urlType;
}
