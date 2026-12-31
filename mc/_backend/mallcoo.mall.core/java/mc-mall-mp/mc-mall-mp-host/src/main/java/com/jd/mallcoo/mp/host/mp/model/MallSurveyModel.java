package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 商场概览模型
 */
@Data
@Schema(description = "商场概览模型")
public class MallSurveyModel {

    /**
     * 商场图片
     */
    @JsonProperty("MallPhoto")
    @Schema(description = "商场图片")
    private String mallPhoto;

    /**
     * 微信小程序base64图片
     */
    @JsonProperty("WeAppImageBASE64Data")
    @Schema(description = "微信小程序base64图片")
    private String weAppImageBASE64Data;

    /**
     * 微信URL
     */
    @JsonProperty("WeixinUrl")
    @Schema(description = "微信URL")
    private String weixinUrl;

    /**
     * 微网站URL
     */
    @JsonProperty("WeSiteUrl")
    @Schema(description = "微网站URL")
    private String weSiteUrl;

    /**
     * 维保结束时间
     */
    @JsonProperty("MaintenanceEndTime")
    @Schema(description = "维保结束时间")
    private LocalDateTime maintenanceEndTime;
}
