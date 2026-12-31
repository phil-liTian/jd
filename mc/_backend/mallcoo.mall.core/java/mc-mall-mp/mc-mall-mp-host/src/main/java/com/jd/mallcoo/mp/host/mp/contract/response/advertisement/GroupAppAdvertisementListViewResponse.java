package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 集团APP广告列表视图响应
 */
@Data
@Schema(description = "集团APP广告列表视图响应")
public class GroupAppAdvertisementListViewResponse {

    @Schema(description = "广告列表")
    private List<AppAdvertisementDto> list;

    @Schema(description = "项目APP列表")
    private List<ProjectAppDto> projectAppList;

    @Schema(description = "分页信息")
    private PagerDto pager;

    /**
     * APP广告DTO
     */
    @Data
    @Schema(description = "APP广告信息")
    public static class AppAdvertisementDto {
        @Schema(description = "ID")
        private Long id;

        @JsonProperty("MallID")
        @Schema(description = "商场ID")
        private Long mallID;

        @JsonProperty("ProjectAppID")
        @Schema(description = "APP信息ID")
        private Long projectAppID;

        @Schema(description = "广告名称")
        private String advertisementName;

        @Schema(description = "广告类型")
        private Integer advertisementType;

        @Schema(description = "开始时间")
        private LocalDateTime startTime;

        @Schema(description = "结束时间")
        private LocalDateTime endTime;

        @Schema(description = "动画效果")
        private Integer animationEffects;

        @Schema(description = "跳转地址")
        private String url;

        @Schema(description = "广告图")
        private String advertisementPhoto;

        @JsonProperty("BGColor")
        @Schema(description = "背景颜色")
        private String bgColor;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private LocalDateTime createTime;

        @Schema(description = "创建人")
        private String creator;

        @Schema(description = "更新时间")
        private LocalDateTime updateTime;

        @Schema(description = "修改人")
        private String updator;
    }

    /**
     * 项目APP DTO
     */
    @Data
    @Schema(description = "项目APP信息")
    public static class ProjectAppDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @JsonProperty("ProjectConfigID")
        @Schema(description = "项目配置ID")
        private Long projectConfigID;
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

        @Schema(description = "分页HTML")
        private String pagerHtml;
    }
}
