package com.jd.mallcoo.mp.host.mp.contract.response.ppreferential;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 优惠配置首页响应
 */
@Data
@Schema(description = "优惠配置首页响应")
public class IndexResponse {

    @Schema(description = "商场ID")
    private Long mallId;
}
