package com.jd.mallcoo.mp.mp.contract.response.weixinmini;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 微信小程序列表响应DTO
 */
@Data
@Schema(description = "微信小程序列表响应")
public class WeixinMiniListResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MiniList")
    @Schema(description = "小程序列表")
    private List<WeixinMiniItemDto> miniList;

    @JsonProperty("AuthMessage")
    @Schema(description = "授权消息")
    private String authMessage;
}
