package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 删除礼品请求
 */
@Data
@Accessors(chain = true)
public class DeleteGiftRequest {
    
    /** 礼品ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 更新人ID */
    private Long updatorID;
    
    /** 更新人名称 */
    private String updator;
}
