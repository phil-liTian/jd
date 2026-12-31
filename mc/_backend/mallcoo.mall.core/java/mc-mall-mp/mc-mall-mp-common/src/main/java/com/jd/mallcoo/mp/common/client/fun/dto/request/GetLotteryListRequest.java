package com.jd.mallcoo.mp.common.client.fun.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取抽奖列表请求
 * 对应 C#: LotteryListParam
 * 字段名必须与 C# 一致（PascalCase），否则 RPC 服务端解析不到
 */
@Data
@Accessors(chain = true)
public class GetLotteryListRequest {

    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;

    /** 抽奖类型 */
    @JsonProperty("LotteryType")
    private Integer lotteryType;

    /** 抽奖名称 */
    @JsonProperty("LotteryName")
    private String lotteryName;

    /** 页码 */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /** 每页大小 */
    @JsonProperty("PageSize")
    private Integer pageSize;
}