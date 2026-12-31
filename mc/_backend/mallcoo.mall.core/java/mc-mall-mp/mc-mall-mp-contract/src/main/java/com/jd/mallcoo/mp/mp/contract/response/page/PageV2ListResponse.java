package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.page.AppletViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面列表响应DTO (PageV2版本)
 */
@Data
@Schema(description = "页面列表响应")
public class PageV2ListResponse {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ApplyList")
    @Schema(description = "应用列表")
    private List<AppletViewModel> applyList;
}
