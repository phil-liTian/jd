package com.jd.mallcoo.mp.host.mp.contract.response.export;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

/**
 * 集团导出Excel列表响应DTO
 */
@Data
@Schema(description = "集团导出Excel列表响应")
public class ExportExcelGroupResponse {

    @Schema(description = "导出类型字典")
    private Map<Integer, String> exportExcelTypeDict;

    @Schema(description = "集团ID")
    private Long mgroupID;
}
