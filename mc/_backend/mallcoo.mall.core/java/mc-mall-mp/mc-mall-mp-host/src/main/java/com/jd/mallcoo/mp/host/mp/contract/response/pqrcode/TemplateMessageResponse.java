package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.dto.PQRTemplateMessageDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 场景模板消息响应
 * 对应 C#: getTemplateMessage 返回
 * 顶层 success/result 保持小写（与 C# Json(new { success, result }) 一致）；
 * result 内字段使用大驼峰（PascalCase），与 C# PQRScene 实体属性一致。
 */
@Data
@Schema(description = "场景模板消息响应")
public class TemplateMessageResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "场景信息")
    private PQRSceneWithTemplate result;

    @Data
    @Schema(description = "带模板消息的场景")
    public static class PQRSceneWithTemplate {

        @JsonProperty("ID")
        @Schema(description = "场景ID")
        private String id;

        @JsonProperty("Scene")
        @Schema(description = "场景")
        private String scene;

        @JsonProperty("ReplyTitle")
        @Schema(description = "回复标题")
        private String replyTitle;

        @JsonProperty("ReplyContent")
        @Schema(description = "回复内容")
        private String replyContent;

        @JsonProperty("ReplyPhoto")
        @Schema(description = "回复图片")
        private String replyPhoto;

        @JsonProperty("TemplateMessage")
        @Schema(description = "模板消息")
        private PQRTemplateMessageDto templateMessage;
    }
}
