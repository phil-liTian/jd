package com.jd.paas.custom.pojo.mongo.pos;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 10:56
 * @Desc TODO
 */
@Data
public class PayInfoEntity {
    /**
     * 支付用户id
     */
    private long userId;

    /**
     * 支付手机号
     */
    private String mobile;

    /**
     * 支付会员卡号
     */
    private String cardNo;

    /**
     * 订单支付单号
     */
    private String payOrderNo;

    /**
     * 支付中心交易单号
     */
    private String payOrderId;

    /**
     * 支付中心
     */
    private String transactionId;

    /**
     * 实付金额
     */
    private double payAmount;

    /**
     * 支付单创建时间
     */
    private LocalDateTime createPayTime;

    /**
     * 支付单过期时间
     */
    private LocalDateTime expireTime;

    /**
     * 实际支付时间
     */
    private LocalDateTime realPayTime;
}
