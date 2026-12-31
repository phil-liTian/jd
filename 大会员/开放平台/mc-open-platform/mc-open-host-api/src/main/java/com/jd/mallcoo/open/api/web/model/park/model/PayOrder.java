package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 支付订单信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PayOrder {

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
}
