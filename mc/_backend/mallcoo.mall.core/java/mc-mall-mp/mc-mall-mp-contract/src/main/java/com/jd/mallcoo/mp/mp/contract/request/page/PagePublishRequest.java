package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面发布请求DTO
 * 对应 pageDoPublish 方法参数
 */
@Data
@Schema(description = "页面发布请求")
public class PagePublishRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @JsonProperty("ID")
    @Schema(description = "草稿ID", required = true)
    private Long id;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("HtmlListData")
    @Schema(description = "HTML列表数据JSON")
    private String htmlListData;

    @JsonProperty("SyncPlatForms")
    @Schema(description = "同步平台列表")
    private List<Integer> syncPlatForms;

    @JsonProperty("SyncName")
    @Schema(description = "同步名称")
    private String syncName;

    @JsonProperty("IsTransfer")
    @Schema(description = "是否转移", example = "false")
    private Boolean isTransfer;

    @JsonProperty("AppId")
    @Schema(description = "应用ID", example = "weixin")
    private String appId;
}
