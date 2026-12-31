package com.jd.mallcoo.mp.host.mp.contract.response.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面配色历史列表响应
 */
@Data
@Schema(description = "页面配色历史列表响应")
public class PageThemeLogListResponse {

    private Long mallId;

    @Schema(description = "历史记录列表")
    private List<PageThemeLogDto> list;

    @Schema(description = "总记录数")
    private Long total;

    @Schema(description = "分页信息")
    private String pager;

    /**
     * 配色历史记录DTO
     */
    @Data
    @Schema(description = "配色历史记录")
    public static class PageThemeLogDto {
        @Schema(description = "记录ID")
        private Long id;

        @Schema(description = "配色ID")
        private Long themeId;

        @Schema(description = "配色名称")
        private String themeName;

        @Schema(description = "操作类型")
        private String operationType;

        @Schema(description = "操作人")
        private String operator;

        @Schema(description = "操作时间")
        private String operationTime;

        @Schema(description = "备注")
        private String remark;
    }
}
