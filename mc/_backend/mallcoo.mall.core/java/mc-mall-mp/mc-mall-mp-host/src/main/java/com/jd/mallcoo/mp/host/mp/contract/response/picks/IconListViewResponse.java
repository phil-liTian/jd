package com.jd.mallcoo.mp.host.mp.contract.response.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 图标列表视图响应
 */
@Data
@Schema(description = "图标列表视图响应")
public class IconListViewResponse {

    @Schema(description = "图标列表")
    private List<IconDto> list;

    @Schema(description = "总记录数")
    private Long total;

    @Schema(description = "分页信息")
    private String pager;

    /**
     * 图标DTO
     */
    @Data
    @Schema(description = "图标信息")
    public static class IconDto {
        @Schema(description = "图标ID")
        private Long id;

        @Schema(description = "图标名称")
        private String name;

        @Schema(description = "图标URL")
        private String url;

        @Schema(description = "分类ID")
        private Long categoryId;

        @Schema(description = "分类名称")
        private String categoryName;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;
    }
}
