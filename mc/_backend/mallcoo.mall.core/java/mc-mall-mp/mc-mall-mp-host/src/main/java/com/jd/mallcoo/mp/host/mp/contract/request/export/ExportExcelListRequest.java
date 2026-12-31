package com.jd.mallcoo.mp.host.mp.contract.request.export;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导出Excel列表请求DTO
 */
@Data
@Schema(description = "导出Excel列表请求")
public class ExportExcelListRequest {

    @Schema(description = "商场ID")
    private Long mallID;
}
