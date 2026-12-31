package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * PDF列表页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "PDF列表页面响应")
public class PDFListResponse {

    @Schema(description = "标题")
    private String title;

    @Schema(description = "商场ID")
    private Long mallID;
}
