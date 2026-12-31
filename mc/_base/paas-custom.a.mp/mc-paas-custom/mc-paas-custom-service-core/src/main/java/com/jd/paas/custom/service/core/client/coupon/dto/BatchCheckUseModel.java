package com.jd.paas.custom.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/6/6 11:45
 * @Desc TODO
 */

@Data
public class BatchCheckUseModel {
    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 优惠券名称
     */
    private String couponName;

    /**
     * 优惠券类型
     */
    private Integer couponType;

    /**
     * 优惠券ID
     */
    private Long couponId;

    /**
     * 验证码
     */
    private String vCode;

    /**
     * CVR ID
     */
    private String cvrId;

    /**
     * CVR 编号
     */
    private String cvrNo;

    /**
     * 优惠金额（单位：元）
     */
    private double reduceMoney;

    /**
     * 抵扣门槛
     */
    private Double deductible;

    /**
     * 生效时间
     */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss")
    private LocalDateTime overdueTime;

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 状态码
     */
    private Integer code;

    /**
     * 状态信息
     */
    private String codeMsg;

    /**
     * 使用状态
     * 0-未使用，1-已使用，2-已过期，等
     */
    private Integer useState;

    /**
     * 券核销规则ID
     */
    private Long couponVerifyRuleId;
}
