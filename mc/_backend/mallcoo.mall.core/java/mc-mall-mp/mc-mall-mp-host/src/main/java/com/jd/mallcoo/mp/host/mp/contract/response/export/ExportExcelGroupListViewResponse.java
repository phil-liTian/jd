package com.jd.mallcoo.mp.host.mp.contract.response.export;

import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团导出Excel列表视图响应DTO
 */
@Data
@Schema(description = "集团导出Excel列表视图响应")
public class ExportExcelGroupListViewResponse {

    @Schema(description = "导出记录列表")
    private List<ExportExcel> list;

    @Schema(description = "分页器HTML")
    private String pager;
}
