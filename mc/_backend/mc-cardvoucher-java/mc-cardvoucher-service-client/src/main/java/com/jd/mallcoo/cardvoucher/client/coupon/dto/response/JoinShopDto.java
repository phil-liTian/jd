package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 核销商家
 */
@Data
public class JoinShopDto {

    /**
     * 商场ID（商家对应的商场ID）
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商家ID
     */
    @JsonProperty("ID")
    private Long id;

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
}
