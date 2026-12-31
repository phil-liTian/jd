package com.jd.mallcoo.mp.common.client.catering.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 获取点菜状态请求
 * 对应 C#: GetOrderDishesStatusRequest
 */
@Data
@Accessors(chain = true)
public class GetOrderDishesStatusRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 店铺ID列表 */
    private List<Long> shopIDs;
}