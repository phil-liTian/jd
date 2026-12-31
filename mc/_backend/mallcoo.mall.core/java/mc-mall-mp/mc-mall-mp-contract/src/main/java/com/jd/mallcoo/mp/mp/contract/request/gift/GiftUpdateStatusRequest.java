package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 礼品状态更新请求
 */
@Data
@Schema(description = "礼品状态更新请求")
public class GiftUpdateStatusRequest {

    /**
     * 礼品ID
     */
    @Schema(description = "礼品ID")
    private Long id;

    /** 商场ID */
    private Long mallID;

    /**
     * 状态
     */
    @Schema(description = "状态")
    private Integer status;
}
