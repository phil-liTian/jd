package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.GeneratePDFDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * PDF下载列表视图 V2 响应
 * 对应 C# PDFListView 方法，分页返回PDF生成任务列表
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Accessors(chain = true)
@Schema(description = "PDF下载列表视图V2响应")
public class PDFListViewV2Response {

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页记录数")
    private Integer pageSize;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "总页数")
    private Integer totalPages;

    @Schema(description = "PDF任务列表")
    private List<GeneratePDFDTOV2> list;
}
