package com.jd.mallcoo.open.contract.proxy.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 回调/通知返回数据
 *
 * @author zhangzhiheng19
 */
public class MallCubeReactionResponse {

    @JsonProperty("code")
    private int code;

    @JsonProperty("result_code")
    private int resultCode;

    @JsonProperty("result_msg")
    private  String resultMsg;

    @JsonProperty("sign")
    private  String sign;
    @JsonProperty("timestamp")
    private  long timestamp;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public int getResultCode() {
        return resultCode;
    }

    public void setResultCode(int resultCode) {
        this.resultCode = resultCode;
    }

    public String getResultMsg() {
        return resultMsg;
    }

    public void setResultMsg(String resultMsg) {
        this.resultMsg = resultMsg;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public long getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(long timestamp) {
        this.timestamp = timestamp;
    }
}
