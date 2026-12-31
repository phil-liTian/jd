package com.jd.mallcoo.cardvoucher.taskservice.email.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发送邮件响应模型
 */
@Data
@Schema(description = "发送邮件响应模型")
public class SendEmailModel {

    /**
     * 状态 1 为成功
     */
    @JsonProperty("status")
    @Schema(description = "状态 1 为成功")
    private Integer status;

    /**
     * 错误信息
     */
    @JsonProperty("errReason")
    @Schema(description = "错误信息")
    private String errReason;
}
