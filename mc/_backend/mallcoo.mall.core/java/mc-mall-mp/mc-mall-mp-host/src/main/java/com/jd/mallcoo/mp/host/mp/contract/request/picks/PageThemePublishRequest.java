package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发布配色请求
 */
@Data
@Schema(description = "发布配色请求")
public class PageThemePublishRequest {

    @Schema(description = "配色ID", required = true)
    private Long ID;

    @Schema(description = "备注", required = true)
    private String remark;
}
