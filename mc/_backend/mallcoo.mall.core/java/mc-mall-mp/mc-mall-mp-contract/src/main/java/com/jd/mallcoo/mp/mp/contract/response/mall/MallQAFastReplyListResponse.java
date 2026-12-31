package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 快捷回复列表视图响应DTO
 * 对应 .NET MallController.MallQAFastReplyListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "快捷回复列表视图响应")
public class MallQAFastReplyListResponse {

    @JsonProperty("MallQAFastReplyList")
    @Schema(description = "快捷回复列表")
    private List<MallQAFastReplyDto> mallQAFastReplyList;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;
}
