package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * APP广告编辑响应
 */
@Data
@Schema(description = "APP广告编辑响应")
public class AppAdvertisementEditResponse {

    @Schema(description = "广告信息")
    private AppAdvertisementDto appAdvertisement;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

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

        @JsonProperty("SysfunctionResID")
        @Schema(description = "跳转地址组件ID")
        private Long sysfunctionResID;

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

        @JsonProperty("CreatorID")
        @Schema(description = "创建人ID")
        private Long creatorID;

        @Schema(description = "创建人")
        private String creator;

        @Schema(description = "更新时间")
        private LocalDateTime updateTime;

        @JsonProperty("UpdatorID")
        @Schema(description = "修改人ID")
        private Long updatorID;

        @Schema(description = "修改人")
        private String updator;
    }
}
