package com.jd.mallcoo.mp.common.client.gift.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

/**
 * 兑换礼品响应
 */
@Data
@Accessors(chain = true)
public class GiftExchangeResultModel {
    
    /** 订单ID */
    private Long orderID;
    
    /** 订单号 */
    private String orderNo;
    
    /** 状态 */
    private Integer status;
    
    /** 状态名称 */
    private String statusName;
    
    /** 消耗积分 */
    private BigDecimal totalBonus;
    
    /** 支付金额 */
    private BigDecimal totalPayMoney;
}
