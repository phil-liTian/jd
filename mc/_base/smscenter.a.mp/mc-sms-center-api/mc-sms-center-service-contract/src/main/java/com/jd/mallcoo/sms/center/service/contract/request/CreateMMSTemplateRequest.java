package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-06-05
 */
public  class CreateMMSTemplateRequest {
    /**
     * 项目MallID
     */
    @ApiModelProperty(value = "项目MallID",name = "MallID")
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 创建模板名称
     */
    @ApiModelProperty(value = "创建模板名称",name = "TemplateName")
    @JsonProperty("TemplateName")
    private String templateName;
    /**
     * 主题
     */
    @ApiModelProperty(value = "主题",name = "Subject")
    @JsonProperty("Subject")
    private String subject;
    /**
     * 以秒为单位
     */
    @ApiModelProperty(value = "以秒为单位",name = "Expire")
    @JsonProperty("Expire")
    private Long expire;
    /**
     * 是否含有参数变量
     */
    @ApiModelProperty(value = "是否含有参数变量",name = "IsParameterVariable")
    @JsonProperty("IsParameterVariable")
    private Boolean hasParameterVariable;

    /**
     * 参数顺序
     */
    @ApiModelProperty(value = "参数顺序",name = "ParameterSort")
    @JsonProperty("ParameterSort")
    private Map<String, Integer> parameterSort;
    /**
     * 短信内容
     * 按帧传
     * 彩信帧信息。模板由多个按顺序排列的帧组成，每帧内包含至多两个按顺序排列的文件组成
     */
    @ApiModelProperty(value = "短信内容:按帧传;彩信帧信息。模板由多个按顺序排列的帧组成，每帧内包含至多两个按顺序排列的文件组成",name = "Attachments")
    @JsonProperty("Attachments")
    private List<List<VideoMMSAttachmentsRequest>> attachments;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getTemplateName() {
        return templateName;
    }

    public void setTemplateName(String templateName) {
        this.templateName = templateName;
    }

    public String getSubject() {
        return subject;
    }

    public void setSubject(String subject) {
        this.subject = subject;
    }

    public Long getExpire() {
        return expire;
    }

    public void setExpire(Long expire) {
        this.expire = expire;
    }

    public Boolean getHasParameterVariable() {
        return hasParameterVariable;
    }

    public void setHasParameterVariable(Boolean hasParameterVariable) {
        this.hasParameterVariable = hasParameterVariable;
    }

    public Map<String, Integer> getParameterSort() {
        return parameterSort;
    }

    public void setParameterSort(Map<String, Integer> parameterSort) {
        this.parameterSort = parameterSort;
    }

    public List<List<VideoMMSAttachmentsRequest>> getAttachments() {
        return attachments;
    }

    public void setAttachments(List<List<VideoMMSAttachmentsRequest>> attachments) {
        this.attachments = attachments;
    }
}
