package com.jd.mallcoo.open.api.web.model.consume.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 消费优惠明细
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumePromotion {

    /**
     * 优惠类型
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 优惠金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 优惠名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 优惠描述
     */
    @JsonProperty("Description")
    private String description;
}
