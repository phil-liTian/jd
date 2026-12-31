package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author lxq
 * @date 2023-06-02
 */
public class MMSRequest{
    /**
     * 项目MallID
     */
    @JsonProperty("MallID")
    @ApiModelProperty(value = "项目MallID",name = "MallID")
    private long mallId;

    /**
     * 发送手机号
      */
    @JsonProperty("Mobiles")
    @ApiModelProperty(value = "发送手机号",name = "Mobiles")
    private List<String> mobiles;

    /**
     * 短信标题
     */
    @JsonProperty("MessageTitle")
    @ApiModelProperty(value = "短信标题",name = "MessageTitle")
    private String messageTitle;
    /**
     * 等于1的时候抛出具体的异常
     */
    @ApiModelProperty(value = "等于1的时候抛出具体的异常",name = "e")
    @JsonProperty("e")
    private int e ;
    /**
     * 来源
     */
    @ApiModelProperty(value = "来源",name = "Source")
    @JsonProperty("Source")
    private String source ;
    /**
     * 发送类型
     */
    @ApiModelProperty(value = "发送类型",name = "SmsSendType")
    @JsonProperty("SmsSendType")
    private Integer smsSendType;

    /**
     *  彩信内容--帧
     */
    @ApiModelProperty(value = "彩信内容--帧",name = "MMSFrames")
    @JsonProperty("MMSFrames")
    private List<MMSFrameRequest> mmsFrames ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
    }

    public String getMessageTitle() {
        return messageTitle;
    }

    public void setMessageTitle(String messageTitle) {
        this.messageTitle = messageTitle;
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

    public Integer getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        this.smsSendType = smsSendType;
    }

    public List<MMSFrameRequest> getMmsFrames() {
        return mmsFrames;
    }

    public void setMmsFrames(List<MMSFrameRequest> mmsFrames) {
        this.mmsFrames = mmsFrames;
    }
}
