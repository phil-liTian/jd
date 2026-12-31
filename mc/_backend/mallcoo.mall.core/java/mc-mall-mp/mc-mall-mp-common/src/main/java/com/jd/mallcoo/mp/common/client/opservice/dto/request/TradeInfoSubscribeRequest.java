package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 交易信息订阅请求
 * 对应 C#: TradeInfoSubscribeRequest
 */
@Data
@Accessors(chain = true)
public class TradeInfoSubscribeRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 是否订阅 */
    private Boolean subscribe;
    
    /** 回调URL */
    private String callbackUrl;
}
