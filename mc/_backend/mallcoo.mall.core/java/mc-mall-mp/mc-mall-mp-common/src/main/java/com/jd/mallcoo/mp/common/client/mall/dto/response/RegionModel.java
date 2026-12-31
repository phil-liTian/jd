package com.jd.mallcoo.mp.common.client.mall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * RegionModel
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class RegionModel {

    @JsonProperty("ID")
    private Long ID;

    @JsonProperty("ParentID")
    private Long ParentID;

    @JsonProperty("Name")
    private String Name;

    @JsonProperty("Depth")
    private Integer Depth;

    @JsonProperty("ZipCode")
    private String ZipCode;

    @JsonProperty("HasDeveloped")
    private Boolean HasDeveloped;

    @JsonProperty("IsHot")
    private Boolean IsHot;
}