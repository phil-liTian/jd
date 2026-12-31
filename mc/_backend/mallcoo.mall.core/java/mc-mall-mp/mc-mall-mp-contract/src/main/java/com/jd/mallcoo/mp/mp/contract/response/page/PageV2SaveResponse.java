package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面V2保存响应DTO
 */
@Data
@Schema(description = "页面V2保存响应")
public class PageV2SaveResponse {

    @JsonProperty("Success")
    private Boolean success;

    @JsonProperty("Err")
    private String err;

    @JsonProperty("DraftID")
    private Long draftID;

    @JsonProperty("PageID")
    private Long pageID;

    @JsonProperty("PageName")
    private String pageName;

    @JsonProperty("PageDesc")
    private String pageDesc;

    @JsonProperty("PageType")
    private Integer pageType;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("ApplyKeyList")
    private List<String> applyKeyList;
}