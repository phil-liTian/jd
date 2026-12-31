package com.jd.mallcoo.cardvoucher.taskservice.email.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 邮件发送请求入参
 */
@Data
@Schema(description = "邮件发送请求入参")
public class SendEmailRequest {

    public SendEmailRequest() {
        this.isHtml = 1;
    }

    @JsonProperty("senderId")
    @Schema(description = "发送者ID")
    private Long senderId;

    @JsonProperty("isHtml")
    @Schema(description = "是否为HTML格式")
    private Integer isHtml;

    @JsonProperty("to")
    @Schema(description = "收件人")
    private String to;

    @JsonProperty("title")
    @Schema(description = "邮件标题")
    private String title;

    @JsonProperty("content")
    @Schema(description = "邮件内容")
    private String content;

    public Integer getIsHtml() {
        return isHtml;
    }

    public void setIsHtml(Integer isHtml) {
        this.isHtml = isHtml;
    }
}
