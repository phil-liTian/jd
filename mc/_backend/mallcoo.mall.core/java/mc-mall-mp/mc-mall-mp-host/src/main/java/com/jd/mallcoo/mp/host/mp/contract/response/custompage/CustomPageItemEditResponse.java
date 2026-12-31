package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 自定义页面项编辑响应
 */
@Data
@Schema(description = "自定义页面项编辑响应")
public class CustomPageItemEditResponse {

    @Schema(description = "自定义页面项模型")
    private CustomPageItemDto model;

    @Schema(description = "列表数据")
    private List<CustomPageItemDto> list;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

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
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "商场ID")
        private Long id;

        @Schema(description = "商场名称")
        private String name;
    }
}
