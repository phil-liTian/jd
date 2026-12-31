package com.jd.mallcoo.mp.host.mp.contract.request.export;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团导出Excel列表请求DTO
 */
@Data
@Schema(description = "集团导出Excel列表请求")
public class ExportExcelGroupRequest {

    @Schema(description = "集团ID")
    private Long mgroupID;
}
