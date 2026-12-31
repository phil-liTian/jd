package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 对话列表响应DTO
 * 对应 .NET MallController.DialogListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "对话列表响应")
public class DialogListResponse {

    @JsonProperty("CommentList")
    @Schema(description = "评论列表")
    private List<CommentDTO> commentList;

    @JsonProperty("Count")
    @Schema(description = "总数")
    private Long count;
}
