package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.host.mp.controller.pqr.PQRTCodeController;
import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取接口数据响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "获取接口数据响应")
public class GetInterfaceDataResponse {

    @Schema(description = "接口数据列表")
    private List<InterfaceDataModel> list;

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
