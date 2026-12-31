package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取礼品订单列表请求
 */
@Data
@Accessors(chain = true)
public class GetGiftOrderListRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 会员ID */
    private Long memberID;
    
    /** 页码 */
    private Integer pageIndex;
    
    /** 页大小 */
    private Integer pageSize;
    
    /** 订单状态 */
    private Integer status;
}
