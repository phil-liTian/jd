package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 反馈管理列表响应DTO
 * 对应 .NET MallController.MallQAList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "反馈管理列表响应")
public class MallQAFastReplyInitResponse {

    @JsonProperty("FastReplyList")
    @Schema(description = "快捷回复列表")
    private List<MallQAFastReplyDto> fastReplyList;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
