package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 分享内容
 */
@Data
@Schema(description = "分享内容")
public class ShareContentModel {
    /**
     * 标题
     */
    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    /**
     * 描述
     */
    @JsonProperty("Desc")
    @Schema(description = "描述")
    private String desc;

    /**
     * 海报
     */
    @JsonProperty("Poster")
    @Schema(description = "海报")
    private String poster;
}