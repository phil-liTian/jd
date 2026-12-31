package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * Saas 短信发送 API 消息
 *
 * @author yuanchengman
 * @date 2021-08-05
 */
public class SmsApiSaasMsg extends SmsApiMsg {
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 短信内容
     */
    @JsonProperty("Message")
    private String message;
    /**
     * 来源
     */
    @JsonProperty("Source")
    private String source;
    /**
     * 发送类型
     */
    @JsonProperty("SmsSendType")
    private Integer smsSendType;

    public SmsApiSaasMsg() {
        this.source = "w3wp";
        this.smsSendType = 0;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }

    public Integer getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        this.smsSendType = smsSendType;
    }
}
