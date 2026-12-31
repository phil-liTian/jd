package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新礼品状态请求
 */
@Data
@Accessors(chain = true)
public class UpdateGiftStatusRequest {
    
    /** 礼品ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 状态 */
    private Integer status;
    
    /** 更新人ID */
    private Long updatorID;
    
    /** 更新人名称 */
    private String updator;
}
