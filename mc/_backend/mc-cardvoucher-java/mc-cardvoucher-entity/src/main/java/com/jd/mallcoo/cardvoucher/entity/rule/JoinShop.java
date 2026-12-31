package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 核销商家
 */
@Data
public class JoinShop {

    /**
     * 商场ID（商家对应的商场ID）
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 商家ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 商家名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 商家Logo
     */
    @JsonProperty("Logo")
    private String logo;

    /**
     * 补差比例（例：75%在此处值为 75.0）
     */
    @JsonProperty("CompenScale")
    private double compenScale;
}