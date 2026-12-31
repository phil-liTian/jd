package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 回复响应DTO
 * 对应 .NET MallController.CommentReply 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "评论回复响应")
public class CommentReplyResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;

    public CommentReplyResponse() {
    }

    public CommentReplyResponse(Boolean success) {
        this.success = success;
    }

    public CommentReplyResponse(Boolean success, String err) {
        this.success = success;
        this.err = err;
    }

    public static CommentReplyResponse ok() {
        return new CommentReplyResponse(true, "");
    }

    public static CommentReplyResponse fail(String err) {
        return new CommentReplyResponse(false, err);
    }
}
