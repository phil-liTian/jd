package com.jd.mallcoo.mp.common.client.gift.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 礼品订单模型
 */
@Data
@Accessors(chain = true)
public class GiftOrderModel {
    
    /** 订单ID */
    private Long orderID;
    
    /** 订单号 */
    private String orderNo;
    
    /** 礼品ID */
    private Long giftID;
    
    /** 礼品名称 */
    private String giftName;
    
    /** 会员ID */
    private Long memberID;
    
    /** 会员名称 */
    private String memberName;
    
    /** 兑换数量 */
    private Integer quantity;
    
    /** 消耗积分 */
    private BigDecimal totalBonus;
    
    /** 支付金额 */
    private BigDecimal totalPayMoney;
    
    /** 状态 */
    private Integer status;
    
    /** 状态名称 */
    private String statusName;
    
    /** 创建时间 */
    private LocalDateTime createTime;
}
