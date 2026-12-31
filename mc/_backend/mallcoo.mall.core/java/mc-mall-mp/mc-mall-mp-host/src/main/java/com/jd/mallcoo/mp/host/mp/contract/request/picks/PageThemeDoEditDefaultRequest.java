package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 使用默认配色请求
 */
@Data
@Schema(description = "使用默认配色请求")
public class PageThemeDoEditDefaultRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;
}
