package com.jd.mallcoo.mp.common.client.fun.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;

/**
 * 抽奖信息模型
 * 对应 C#: LotteryListItemModel
 * 字段名必须与 C# 一致（PascalCase），否则 RPC 反序列化失败
 */
@Data
@Accessors(chain = true)
public class LotteryInfoModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 类型名称
     */
    @JsonProperty("TypeStr")
    private String type;

    /**
     * 抽奖开始时间
     */
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    /**
     * 抽奖结束时间
     */
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    /**
     * 游戏活动说明
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 游戏说明
     */
    @JsonProperty("Pact")
    private String pact;

    /**
     * 是否每天机会清零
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

    /**
     * 状态 1|启用 0|禁用 -1|删除
     * 注：C# LotteryListItemModel 无此字段，保留供 SysfunctionController 本地组装使用
     */
    private Integer status;
}
