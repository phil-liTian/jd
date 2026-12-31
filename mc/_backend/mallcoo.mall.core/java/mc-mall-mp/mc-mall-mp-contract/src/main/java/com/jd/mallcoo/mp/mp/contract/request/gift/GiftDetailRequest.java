package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 礼品详情请求
 */
@Data
@Schema(description = "礼品详情请求")
public class GiftDetailRequest {

    /**
     * 礼品ID
     */
    @Schema(description = "礼品ID")
    private Long id;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;
}
