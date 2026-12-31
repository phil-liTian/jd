package com.jd.mallcoo.mp.host.mp.contract.request.export;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团导出Excel列表视图请求DTO
 */
@Data
@Schema(description = "集团导出Excel列表视图请求")
public class ExportExcelGroupListViewRequest {

    @Schema(description = "集团ID")
    private Long mgroupID;

    @Schema(description = "导出类型")
    private Integer exportexceltype;

    @Schema(description = "导出开始时间")
    private String exportintimestart;

    @Schema(description = "导出结束时间")
    private String exportintimeend;

    @Schema(description = "导出状态")
    private Integer exportexcelstatus;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
