package com.jd.mallcoo.mp.common.client.lottery.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取抽奖基本信息请求
 * 对应 C#: GetBasicInformationLotteryParam
 */
@Data
@Accessors(chain = true)
public class GetBasicInfoLotteryRequest {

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
     * 页大小
     */
    private Integer pageSize;

    /**
     * 页码
     */
    private Integer pageIndex;

    /**
     * 排序字段
     */
    private String sf;

    /**
     * 排序方向
     */
    private String sd;
}
