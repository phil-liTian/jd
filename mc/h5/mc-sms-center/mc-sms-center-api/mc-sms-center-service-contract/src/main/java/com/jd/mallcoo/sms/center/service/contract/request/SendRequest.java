package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-05-23
 */
@ApiModel("发送短信")
public class SendRequest {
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
     * 批量发送手机号
     */
    @JsonProperty("Mobiles")
    @ApiModelProperty(value = "批量发送手机号",name = "Mobiles")
    private List<String> mobiles;
    /**
     * 消息
     */
    @JsonProperty("Message")
    @ApiModelProperty(value = "消息",name = "Message")
    private String message;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @ApiModelProperty(value = "验证码",name = "VCode")
    private String vCode;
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
     * 1.一般内容（普通短信）
     * 2.语音
     * 3.一般内容并记录
     * （目前用于区分普通短信，作用于：熔断，预警短信等）
     */
    @JsonProperty("SmsSendType")
    @ApiModelProperty(value = "短信类型",name = "SmsSendType")
    private int smsSendType;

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
     * 附加参数
     */
    @JsonProperty("AddParam")
    @ApiModelProperty(value = "附加参数",name = "AddParam")
    private Map<String,String>  addParam;

    public Map<String, String> getAddParam() {
        return addParam;
    }

    public void setAddParam(Map<String, String> addParam) {
        this.addParam = addParam;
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

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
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

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }
}
