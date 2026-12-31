package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 快捷回复列表响应DTO
 * 对应 .NET MallController.MallQAFastReplyList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "快捷回复列表响应")
public class MallQAFastReplyResponse {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
