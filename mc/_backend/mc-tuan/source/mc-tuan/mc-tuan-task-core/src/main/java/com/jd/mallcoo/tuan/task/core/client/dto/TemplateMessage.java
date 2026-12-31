package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import org.apache.commons.lang3.StringUtils;
import org.springframework.messaging.MessageChannel;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 模板消息请求
 */
@Data
public class TemplateMessage {
    /**
     * 商场编号 必填
     */
    @JsonProperty("MallId")
    @Schema(description = "商场编号 必填")
    private Integer mallId;

    /**
     * 渠道
     */
    @JsonProperty("Channel")
    @Schema(description = "渠道")
    private MessageChannel channel;

    /**
     * 业务单号
     */
    @JsonProperty("BusinessId")
    @Schema(description = "业务单号")
    private String businessId;

    /**
     * 业务模块编号 必填
     */
    @JsonProperty("BusinessModuleId")
    @Schema(description = "业务模块编号 必填")
    private String businessModuleId;

    /**
     * 业务节点编号 必填
     */
    @JsonProperty("BusinessNodeId")
    @Schema(description = "业务节点编号 必填")
    private String businessNodeId;

    /**
     * 消息参数
     */
    @JsonProperty("Parameters")
    @Schema(description = "消息参数")
    private Map<String, String> parameters;

    /**
     * 消息接收人
     */
    @JsonProperty("UserId")
    @Schema(description = "消息接收人")
    private Long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 定时发送时间
     */
    @JsonProperty("SendAt")
    @Schema(description = "定时发送时间")
    private LocalDateTime sendAt;

    @JsonProperty("Redirect")
    @Schema(description = "Redirect")
    private String redirect;

    /**
     * 定制的过期时间,分钟
     */
    @JsonProperty("CustomExpireMinutes")
    @Schema(description = "定制的过期时间,分钟")
    private Long customExpireMinutes;

    /**
     * 小程序appid，必须与发模板消息的公众号是绑定关联关系，暂不支持小游戏
     */
    @JsonProperty("MiniProgramAppId")
    @Schema(description = "小程序appid，必须与发模板消息的公众号是绑定关联关系，暂不支持小游戏")
    private String miniProgramAppId;

    /**
     * 小程序具体页面路径，支持带参数（示例index?foo=bar），要求该小程序已发布，暂不支持小游戏
     */
    @JsonProperty("MiniProgramPagepath")
    @Schema(description = "小程序具体页面路径，支持带参数（示例index?foo=bar），要求该小程序已发布，暂不支持小游戏")
    private String miniProgramPagepath;

    public static boolean validateMessage(TemplateMessage message, StringBuilder errMessage, boolean ignoreUserId) {
        if (errMessage == null) {
            errMessage = new StringBuilder();
        }
        if (message == null) {
            errMessage.append("对象不能为Null");
            return false;
        }

        if (message.getMallId() < 1) {
            errMessage.append("MallId不能小于1");
        }

        if (StringUtils.isEmpty(message.getBusinessModuleId())) {
            errMessage.append("ModuleId不能为Null");
        }

        if (StringUtils.isEmpty(message.getBusinessNodeId())) {
            errMessage.append("NodeId不能为Null");
        }

        if (!ignoreUserId) {
            errMessage.append(validateUserId(message));
        }

        if (message.getSendAt() != null && message.getCustomExpireMinutes() != null && message.getSendAt().plusMinutes(message.getCustomExpireMinutes()).isBefore(LocalDateTime.now())) {
            errMessage.append("定时发送时间将过期");
        }

        return StringUtils.isEmpty(errMessage.toString());
    }

    public static boolean validateMessage(TemplateMessage message, StringBuilder errMessage) {
        return validateMessage(message, errMessage, false);
    }

    /**
     * 验证模板消息的用户ID 如果传入手机号，则不用验证用户ID
     * @param message 需要验证的消息
     */
    private static String validateUserId(TemplateMessage message) {
        String text = "";
        if (message.getUserId() < 1 && StringUtils.isEmpty(message.getMobile())) {
            text += "UserId和手机号不能同时为空";
        }
        return text;
    }
}
