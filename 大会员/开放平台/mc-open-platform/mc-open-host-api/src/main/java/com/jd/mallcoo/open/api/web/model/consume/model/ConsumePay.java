package com.jd.mallcoo.open.api.web.model.consume.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.enums.PayType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 消费支付明细
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumePay {

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    private PayType payType;

    /**
     * 支付金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 支付流水号
     */
    @JsonProperty("SerialNo")
    private String serialNo;
}
