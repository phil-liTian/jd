package com.jd.mallcoo.mp.common.client.catering.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * VIP开通请求
 * 对应 C#: OpenVipRequest
 */
@Data
@Accessors(chain = true)
public class OpenVipRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 店铺ID */
    private Long shopID;
    
    /** 类型 (1:开通, 0:关闭) */
    private Integer type;
}