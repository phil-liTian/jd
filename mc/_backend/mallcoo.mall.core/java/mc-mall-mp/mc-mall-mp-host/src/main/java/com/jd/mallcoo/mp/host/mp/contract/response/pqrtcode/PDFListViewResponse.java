package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * PDF列表视图响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "PDF列表视图响应")
public class PDFListViewResponse {

    @Schema(description = "PDF列表")
    private List<GeneratePDF> list;

    @Schema(description = "当前用户名")
    private String currentUserName;

    @Schema(description = "分页信息")
    private PagerDto pager;

    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {

        @Schema(description = "当前页码")
        private Integer pageIndex;

        @Schema(description = "每页记录数")
        private Integer pageSize;

        @Schema(description = "总记录数")
        private Long totalCount;

        @Schema(description = "总页数")
        private Integer totalPages;

        @Schema(description = "分页HTML")
        private String pagerHtml;
    }
}
