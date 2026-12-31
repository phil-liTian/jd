package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商品库响应
 * 对应 C#: ProductChannelResponse
 */
@Data
public class ProductChannelResponse {

    /**
     * 商品库ID
     */
    @JsonProperty("ID")
    @Schema(description = "商品库ID")
    private Long id;

    /**
     * 商品库名称
     */
    @JsonProperty("Name")
    @Schema(description = "商品库名称")
    private String name;
}
