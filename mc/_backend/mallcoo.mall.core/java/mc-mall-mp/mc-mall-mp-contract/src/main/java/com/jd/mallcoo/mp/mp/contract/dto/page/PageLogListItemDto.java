package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 页面历史记录列表项DTO
 * 对齐 page-edit-init.ts mock 中 PageLogListView 的 item 结构
 */
@Data
@Schema(description = "页面历史记录列表项")
public class PageLogListItemDto {

    @Schema(description = "配置名称")
    @JsonProperty("PageSettingName")
    private String pageSettingName;

    @Schema(description = "更新时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "更新人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "备注")
    @JsonProperty("Remark")
    private String remark;
}
