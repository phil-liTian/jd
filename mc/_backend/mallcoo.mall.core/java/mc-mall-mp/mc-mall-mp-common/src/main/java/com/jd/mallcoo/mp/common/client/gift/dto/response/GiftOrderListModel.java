package com.jd.mallcoo.mp.common.client.gift.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 礼品订单列表模型
 */
@Data
@Accessors(chain = true)
public class GiftOrderListModel {
    
    /** 订单列表 */
    private List<GiftOrderModel> list;
    
    /** 总记录数 */
    private Long count;
}
