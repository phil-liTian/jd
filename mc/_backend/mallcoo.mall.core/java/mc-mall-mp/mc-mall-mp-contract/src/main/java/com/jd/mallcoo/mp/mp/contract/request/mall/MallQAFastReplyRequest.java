package com.jd.mallcoo.mp.mp.contract.request.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 快捷回复请求DTO
 */
@Data
@Schema(description = "快捷回复请求")
public class MallQAFastReplyRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "回复名称")
    private String name;

    @JsonProperty("Content")
    @Schema(description = "回复内容")
    private String content;
}