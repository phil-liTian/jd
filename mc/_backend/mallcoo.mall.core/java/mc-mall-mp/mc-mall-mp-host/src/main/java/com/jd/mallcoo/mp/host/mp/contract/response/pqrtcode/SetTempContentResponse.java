package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置模板页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "设置模板页面响应")
public class SetTempContentResponse {

    @Schema(description = "小票二维码ID")
    private Long smallTicketQRCID;

    @Schema(description = "商场ID")
    private Long mallID;
}
