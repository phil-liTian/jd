package com.jd.mallcoo.open.api.web.model.score.param.v2;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 消费优惠信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumePromotion {

    /**
     * 优惠金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 优惠类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 优惠名称
     */
    @JsonProperty("Name")
    private String name;
}
