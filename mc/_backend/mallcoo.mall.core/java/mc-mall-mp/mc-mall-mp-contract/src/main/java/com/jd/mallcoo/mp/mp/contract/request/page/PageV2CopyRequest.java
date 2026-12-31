package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面V2复制请求DTO
 */
@Data
@Schema(description = "页面V2复制请求")
public class PageV2CopyRequest {

    @JsonProperty("PageID")
    private Long pageId;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("SettingName")
    private String settingName;

    @JsonProperty("PlatForms")
    private List<Integer> platForms;

    @JsonProperty("ApplyGuidList")
    private List<String> applyGUIDList;
}
