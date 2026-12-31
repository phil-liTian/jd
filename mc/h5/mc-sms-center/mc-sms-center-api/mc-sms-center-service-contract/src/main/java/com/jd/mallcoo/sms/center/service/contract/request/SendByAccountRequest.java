package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-04-19
 */
@ApiModel("发送短信")
public class SendByAccountRequest {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号", name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @ApiModelProperty(value = "商场ID",name = "MallID")
    private long mallId;
    /**
     * 消息
     */
    @JsonProperty("Message")
    @ApiModelProperty(value = "消息",name = "Message")
    private String message;
    /**
     * 等于1的时候抛出具体的异常
     */
    @JsonProperty("e")
    @ApiModelProperty(value = "等于1的时候抛出具体的异常",name = "e")
    private int e;
    /**
     * 来源
     */
    @JsonProperty("Source")
    @ApiModelProperty(value = "来源",name = "Source")
    private  String  source;
    /**
     *短信类型
     * 0：验证码
     * 1.营销短信
     * 2.单发营销
     * 3.彩信短信
     * 4.视频彩信
     * 5.通知短信
     * （目前用于区分普通短信，作用于：熔断，预警短信等）
     */
    @JsonProperty("SmsSendType")
    @ApiModelProperty(value = "短信类型",name = "Source")
    private int smsSendType;

    /**
     *短信类型
     * 0：验证码
     * 1.营销短信
     * 2.单发营销
     * 3.彩信短信
     * 4.视频彩信
     * 5.通知短信
     * （目前用于区分普通短信，作用于：熔断，预警短信等）
     */
    @JsonProperty("UserId")
    @ApiModelProperty(value = "短信类型",name = "UserId")
    private String userId;

    /**
     * 消息Id
     */
    @JsonProperty("MsgId")
    @ApiModelProperty(value = "消息ID(用于结果回调)",name = "MsgId")
    private  String msgId;
    /**
     * 是否异步HasAsync
     */
    @JsonProperty("AsyncNotifyResult")
    @ApiModelProperty(value = "是否异步",name = "AsyncNotifyResult")
    private boolean hasAsync;
    /**
     * cdp
     */
    @JsonProperty("ProjectType")
    @ApiModelProperty(value = "项目类型",name = "ProjectType")
    private  String projectType;

    /**
     * 配置ID
     */
    @JsonProperty("SettingId")
    @ApiModelProperty(value = "配置ID",name = "SettingId")
    private  String settingId;

    public String getSettingId() {
        return settingId;
    }

    public void setSettingId(String settingId) {
        this.settingId = settingId;
    }

    public String getProjectType() {
        return projectType;
    }

    public void setProjectType(String projectType) {
        this.projectType = projectType;
    }

    public String getMsgId() {
        return msgId;
    }

    public void setMsgId(String msgId) {
        this.msgId = msgId;
    }

    public boolean isHasAsync() {
        return hasAsync;
    }

    public void setHasAsync(boolean hasAsync) {
        this.hasAsync = hasAsync;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public int getE() {
        return e;
    }

    public void setE(int e) {
        this.e = e;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }

    public int getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(int smsSendType) {
        this.smsSendType = smsSendType;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }
}
