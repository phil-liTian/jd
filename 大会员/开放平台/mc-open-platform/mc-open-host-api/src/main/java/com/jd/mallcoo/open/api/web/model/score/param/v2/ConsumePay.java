package com.jd.mallcoo.open.api.web.model.score.param.v2;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 消费支付信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumePay {

    /**
     * 支付金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 支付类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 支付名称
     */
    @JsonProperty("Name")
    private String name;
}
