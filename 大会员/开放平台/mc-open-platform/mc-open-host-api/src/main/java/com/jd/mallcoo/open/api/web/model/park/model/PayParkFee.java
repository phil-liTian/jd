package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 缴费代扣2.0返回信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PayParkFee {

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 支付状态
     */
    private Integer payStatus;

    /**
     * 支付金额(分)
     */
    private Integer payAmount;

    /**
     * 免费时长(分钟)
     */
    private Integer freeMinutes;
}
