package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-06-05
 */
public  class MMSV2Request {
    /**
     * 商场MallID
     */
    @JsonProperty("MallID")
    @ApiModelProperty(value = "商场MallID",name = "MallID")
    private long mallId ;
    /**
     * 提交号，客户端提供，作为客户端的提交标识长度不超过32位
     */
    @JsonProperty("SubmitNo")
    @ApiModelProperty(value = "提交号，客户端提供，作为客户端的提交标识长度不超过32位",name = "SubmitNo")
    private String submitNo ;
    /**
     * 模板ID
     */
    @JsonProperty("TemplateId")
    @ApiModelProperty(value = "模板ID",name = "TemplateId")
    private String templateId ;
    /// <summary>
    /// 是否含有参数变量
    /// </summary>
    @JsonProperty("IsParameterVariable")
    @ApiModelProperty(value = "是否含有参数变量",name = "IsParameterVariable")
    private boolean hasParameterVariable ;
    /// <summary>
    /// 参数
    /// </summary>
    @JsonProperty("MobileAndParameters")
    @ApiModelProperty(value = "参数",name = "MobileAndParameters")
    private List<VideoMMSMobileAndParameterRequest> mobileAndParameters ;
    /// <summary>
    /// 参数顺序
    /// </summary>
    @JsonProperty("ParameterSort")
    @ApiModelProperty(value = "参数顺序",name = "ParameterSort")
    private Map<String, Integer> parameterSort ;
    /// <summary>
    /// 发送手机号
    /// </summary>
    @JsonProperty("Mobiles")
    @ApiModelProperty(value = "手机号",name = "Mobiles")
    private List<String> mobiles ;

    /// <summary>
    /// 短信内容
    /// 按帧传
    /// 彩信帧信息。模板由多个按顺序排列的帧组成，每帧内包含至多两个按顺序排列的文件组成
    /// </summary>
    @JsonProperty("Attachments")
    @ApiModelProperty(value = "短信内容:按帧传;彩信帧信息。模板由多个按顺序排列的帧组成，每帧内包含至多两个按顺序排列的文件组成",name = "Attachments")
    private List<List<VideoMMSAttachmentsRequest>> attachments ;

    /**
     * 是否异步HasAsync
     */
    @JsonProperty("AsyncNotifyResult")
    @ApiModelProperty(value = "是否异步",name = "AsyncNotifyResult")
    private boolean hasAsync;

    public boolean isHasAsync() {
        return hasAsync;
    }

    public void setHasAsync(boolean hasAsync) {
        this.hasAsync = hasAsync;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getSubmitNo() {
        return submitNo;
    }

    public void setSubmitNo(String submitNo) {
        this.submitNo = submitNo;
    }

    public String getTemplateId() {
        return templateId;
    }

    public void setTemplateId(String templateId) {
        this.templateId = templateId;
    }

    public boolean isHasParameterVariable() {
        return hasParameterVariable;
    }

    public void setHasParameterVariable(boolean hasParameterVariable) {
        this.hasParameterVariable = hasParameterVariable;
    }

    public List<VideoMMSMobileAndParameterRequest> getMobileAndParameters() {
        return mobileAndParameters;
    }

    public void setMobileAndParameters(List<VideoMMSMobileAndParameterRequest> mobileAndParameters) {
        this.mobileAndParameters = mobileAndParameters;
    }

    public Map<String, Integer> getParameterSort() {
        return parameterSort;
    }

    public void setParameterSort(Map<String, Integer> parameterSort) {
        this.parameterSort = parameterSort;
    }

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
    }

    public List<List<VideoMMSAttachmentsRequest>> getAttachments() {
        return attachments;
    }

    public void setAttachments(List<List<VideoMMSAttachmentsRequest>> attachments) {
        this.attachments = attachments;
    }
}
