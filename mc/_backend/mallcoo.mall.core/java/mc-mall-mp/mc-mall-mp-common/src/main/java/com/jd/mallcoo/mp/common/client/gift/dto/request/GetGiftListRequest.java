package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取礼品列表请求
 * 对应 C#: GiftListRequest
 */
@Data
@Accessors(chain = true)
public class GetGiftListRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 礼品名称（关键字） */
    private String name;
    
    /** 页码 */
    private Integer pageIndex;
    
    /** 每页大小 */
    private Integer pageSize;
}