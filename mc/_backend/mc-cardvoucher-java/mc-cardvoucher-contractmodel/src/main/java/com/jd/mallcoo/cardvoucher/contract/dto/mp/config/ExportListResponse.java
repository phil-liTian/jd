package com.jd.mallcoo.cardvoucher.contract.dto.mp.config;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UserExportTaskModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 导出任务列表响应（含分页数据）
 */
@Data
@Schema(description = "导出任务列表响应")
public class ExportListResponse {

    @Schema(description = "导出任务列表")
    private List<UserExportTaskModel> list;

    @Schema(description = "总数量")
    private long total;
}
