package com.jd.mallcoo.mp.mp.contract.response.ics;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 智能客服账号列表数据响应DTO
 * 对应 .NET IcsController.AccountListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "智能客服账号列表数据响应")
public class AccountListViewResponse {

    @Schema(description = "视图名称")
    private String view;

    @Schema(description = "账号列表")
    private List<IcsAccountDto> list;

    @Schema(description = "总记录数")
    private Long total;

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页大小")
    private Integer pageSize;

    @Schema(description = "分页HTML")
    private String pager;

    /**
     * 分页DTO
     */
    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {
        @Schema(description = "当前页码")
        private Integer pageIndex;

        @Schema(description = "每页大小")
        private Integer pageSize;

        @Schema(description = "总记录数")
        private Long totalCount;

        @Schema(description = "总页数")
        private Integer totalPages;

        @Schema(description = "分页HTML")
        private String pagerHtml;
    }
}
