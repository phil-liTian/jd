package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 渠道扩展信息
 */
@Data
public class ChannelExtendInfo {

    /**
     * 主标题
     */
    @Schema(description = "主标题")
    @JsonProperty("MainTitle")
    private String mainTitle;

    /**
     * 副标题
     */
    @Schema(description = "副标题")
    @JsonProperty("SubTitle")
    private String subTitle;
}
