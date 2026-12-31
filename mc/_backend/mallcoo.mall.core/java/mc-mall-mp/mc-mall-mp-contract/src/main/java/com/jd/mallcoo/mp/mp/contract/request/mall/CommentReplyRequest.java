package com.jd.mallcoo.mp.mp.contract.request.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 评论回复请求
 */
@Data
@Schema(description = "评论回复请求")
public class CommentReplyRequest {

    @JsonProperty("ID")
    @Schema(description = "评论ID")
    private Long id;

    @JsonProperty("CommentType")
    @Schema(description = "评论类型")
    private String commentType;

    @JsonProperty("RID")
    @Schema(description = "回复ID")
    private String rid;

    @JsonProperty("ReplyContent")
    @Schema(description = "回复内容")
    private String replyContent;
}
