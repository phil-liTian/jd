package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 评论列表响应DTO
 * 对应 .NET MallController.CommentListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "评论列表响应")
public class CommentListResponse {

    @JsonProperty("CommentList")
    @Schema(description = "评论列表")
    private List<CommentDTO> commentList;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;
}
