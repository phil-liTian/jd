package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class ShareModel {
    /**
     * 图片地址
     */
    @Schema(description = "图片地址")
    @JsonProperty("Picture")
    private String picture;
    /**
     * 标题
     */
    @Schema(description = "标题")
    @JsonProperty("Title")
    private String title;
    /**
     * 内容
     */
    @Schema(description = "内容")
    @JsonProperty("Content")
    private String content;
}
