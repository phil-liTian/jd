package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 页面V2历史记录列表项DTO
 */
@Data
@Schema(description = "页面V2历史记录列表项")
public class PageV2LogListItemDto {

    @Schema(description = "记录ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "页面ID")
    @JsonProperty("PageId")
    private Long pageId;

    @Schema(description = "配置名称")
    @JsonProperty("SettingName")
    private String settingName;

    @Schema(description = "操作类型")
    @JsonProperty("OperateType")
    private String operateType;

    @Schema(description = "操作人")
    @JsonProperty("Operator")
    private String operator;

    @Schema(description = "操作时间")
    @JsonProperty("OperateTime")
    private Date operateTime;

    @Schema(description = "备注")
    @JsonProperty("Remark")
    private String remark;
}
