package com.jd.mallcoo.mp.common.client.read.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取抽奖列表请求
 * 对应 C#: ReadApiClient.GetLotteryList 参数
 */
@Data
@Accessors(chain = true)
public class GetLotteryListRequest {
    
    /** 商场ID */
    private Long mid;
}