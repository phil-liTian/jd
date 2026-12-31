package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 核销商场
 */
@Data
public class JoinMall {

    /**
     * 商场ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 商场名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 商场Logo
     */
    @JsonProperty("Logo")
    private String logo;
}