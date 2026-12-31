package com.jd.mallcoo.mp.host.mp.contract.response.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 图标列表响应
 */
@Data
@Schema(description = "图标列表响应")
public class IconListResponse {

    @Schema(description = "图标分类列表")
    private List<IconCategoryDto> categoryList;

    @Schema(description = "图标列表")
    private List<IconDto> iconList;

    /**
     * 图标分类DTO
     */
    @Data
    @Schema(description = "图标分类")
    public static class IconCategoryDto {
        @Schema(description = "分类ID")
        private Long id;

        @Schema(description = "分类名称")
        private String name;

        @Schema(description = "排序")
        private Integer rank;
    }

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

        @Schema(description = "状态")
        private Integer status;
    }
}
