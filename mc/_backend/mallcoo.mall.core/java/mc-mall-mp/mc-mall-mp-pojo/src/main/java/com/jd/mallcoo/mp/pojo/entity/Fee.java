package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 手续费(内部类,用于其他表的字段)
 */
@Data
public class Fee {

    /**
     * 支付类型
     * <p>枚举类型: PayType</p>
     */
    @Field("PayType")
    private Integer payType;

    /**
     * 手续费(百分比值,单位:%)
     */
    @Field("HandleFee")
    private BigDecimal handleFee;

    /**
     * 服务费(单位:￥)
     */
    @Field("ServiceFee")
    private BigDecimal serviceFee;

    public Fee() {
        this.payType = 0; // PayType.AliPay
        this.handleFee = new BigDecimal("2.5");
        this.serviceFee = new BigDecimal("1");
    }

    public Fee(Integer payType, BigDecimal handleFee, BigDecimal serviceFee) {
        this.payType = payType;
        this.handleFee = handleFee;
        this.serviceFee = serviceFee;
    }
}
