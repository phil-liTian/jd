package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 系统功能资源 DTO
 * 对应 C#: Mc.Mall.Service.ContractModel.SysfunctionResModel
 */
@Data
public class SysfunctionResDTO {

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("ID")
    private Long id;

    @JsonProperty("CmsType")
    private Integer cmsType;

    @JsonProperty("Url")
    private String url;

    @JsonProperty("OptionType")
    private Integer optionType;

    @JsonProperty("OptionLevel1")
    private Integer optionLevel1;

    @JsonProperty("OptionLevel2")
    private Integer optionLevel2;

    @JsonProperty("CategoryID")
    private Long categoryID;

    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    @JsonProperty("RefID")
    private Long refID;

    @JsonProperty("RefName")
    private String refName;

    @JsonProperty("JsEvent")
    private String jsEvent;

    @JsonProperty("Miniprogram")
    private com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResMiniprogram miniprogram;

    @JsonProperty("CustomizeUrls")
    private List<com.jd.mallcoo.mp.common.client.mall.dto.response.CustomizeUrl> customizeUrls;

    @JsonProperty("Remarks")
    private String remarks;
}
