package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 自定义页面项列表视图响应
 */
@Data
@Schema(description = "自定义页面项列表视图响应")
public class CustomPageItemListViewResponse {

    @Schema(description = "用途类型字典")
    private Map<Integer, String> usedForTypeDic;

    @Schema(description = "列表数据")
    private List<CustomPageItemDto> list;

    @Schema(description = "分页信息")
    private PagerDto pager;

    /**
     * 自定义页面项DTO
     */
    @Data
    @Schema(description = "自定义页面项信息")
    public static class CustomPageItemDto {
        @Schema(description = "ID")
        private Long id;

        @JsonProperty("MallID")
        @Schema(description = "商场ID")
        private Long mallID;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "用途类型")
        private Integer usedForType;

        @Schema(description = "排序")
        private Integer sort;

        @Schema(description = "创建时间")
        private String createTime;

        @Schema(description = "更新时间")
        private String updateTime;
    }

    /**
     * 分页信息DTO
     */
    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {
        @Schema(description = "页码")
        private Integer pageIndex;

        @Schema(description = "页大小")
        private Integer pageSize;

        @Schema(description = "总记录数")
        private Long totalCount;

        @Schema(description = "总页数")
        private Integer totalPages;
    }
}
