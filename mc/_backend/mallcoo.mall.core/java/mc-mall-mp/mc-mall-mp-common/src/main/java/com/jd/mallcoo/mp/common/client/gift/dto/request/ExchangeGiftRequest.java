package com.jd.mallcoo.mp.common.client.gift.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 兑换礼品请求
 */
@Data
@Accessors(chain = true)
public class ExchangeGiftRequest {
    
    /** 礼品ID */
    private Long giftID;
    
    /** 商场ID */
    private Long mallID;
    
    /** 会员ID */
    private Long memberID;
    
    /** 兑换数量 */
    private Integer quantity;
    
    /** 收货地址 */
    private String address;
    
    /** 收货人 */
    private String consignee;
    
    /** 联系电话 */
    private String phone;
}
