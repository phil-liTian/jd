package com.jd.mallcoo.mp.host.mp.contract.request.custompage;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 自定义页面项批量保存请求
 */
@Data
@Schema(description = "自定义页面项批量保存请求")
public class DoSaveListRequest {

    @Schema(description = "自定义页面项")
    private CustomPageItemDto customPageItem;

    @Schema(description = "商场ID列表")
    private List<Long> mallIdList;

    /**
     * 自定义页面项DTO
     */
    @Data
    @Schema(description = "自定义页面项信息")
    public static class CustomPageItemDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "商场ID")
        private Long mallID;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "用途类型")
        private Integer usedForType;

        @Schema(description = "HTML内容")
        private String html;

        @Schema(description = "JS内容")
        private String js;

        @Schema(description = "CSS内容")
        private String css;

        @Schema(description = "排序")
        private Integer sort;

        @Schema(description = "创建时间")
        private String createTime;

        @Schema(description = "更新时间")
        private String updateTime;
    }
}
