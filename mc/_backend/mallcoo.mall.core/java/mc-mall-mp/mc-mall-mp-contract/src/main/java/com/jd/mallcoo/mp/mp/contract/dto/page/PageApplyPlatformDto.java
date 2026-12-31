package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 页面应用到平台DTO
 */
@Data
@Schema(description = "页面应用到平台")
public class PageApplyPlatformDto {

    @JsonProperty("Guid")
    @Schema(description = "唯一值")
    private String guid;

    @JsonProperty("AppID")
    @Schema(description = "AppID")
    private String appID;

    @JsonProperty("PlatForm")
    @Schema(description = "平台")
    private Integer platForm;

    @JsonProperty("PlatFormDesc")
    @Schema(description = "平台描述")
    private String platFormDesc;

    @JsonProperty("PageType")
    @Schema(description = "页面类型")
    private Integer pageType;

    @JsonProperty("PageTypeDesc")
    @Schema(description = "页面类型描述")
    private String pageTypeDesc;

    @JsonProperty("PageStatus")
    @Schema(description = "页面状态【0、未上架；1、已上架；2、删除】")
    private Integer pageStatus;

    @JsonProperty("PageStatusDesc")
    @Schema(description = "页面状态描述")
    private String pageStatusDesc;

    @JsonProperty("OperatorID")
    @Schema(description = "操作人ID")
    private Long operatorID;

    @JsonProperty("Operator")
    @Schema(description = "操作人")
    private String operator;

    @JsonProperty("OperateTime")
    @Schema(description = "操作时间")
    private LocalDateTime operateTime;
}