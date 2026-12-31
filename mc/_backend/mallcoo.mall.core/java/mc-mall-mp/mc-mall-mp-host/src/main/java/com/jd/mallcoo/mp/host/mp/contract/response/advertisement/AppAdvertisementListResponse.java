package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * APP广告列表响应
 */
@Data
@Schema(description = "APP广告列表响应")
public class AppAdvertisementListResponse {

    @Schema(description = "商场ID")
    private Long mallID;
}
