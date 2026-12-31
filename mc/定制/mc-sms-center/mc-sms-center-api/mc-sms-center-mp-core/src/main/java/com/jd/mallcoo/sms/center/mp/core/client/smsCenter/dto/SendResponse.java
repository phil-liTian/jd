package com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-05-23
 */
public class SendResponse<T> {

    /**
     * code
     */
    @ApiModelProperty(value = "Code", name = "Code")
    @JsonProperty("Code")
    private int code;
    /**
     * 错误信息
     */
    @ApiModelProperty(value = "错误信息", name = "Message")
    @JsonProperty("Message")
    private String message;
    /**
     * m
     */
    @ApiModelProperty(value = "接口访问结果(1/0)1成功 0失败", name = "m")
    @JsonProperty("m")
    private int  m;
    /**
     * 错误信息
     */
    @ApiModelProperty(value = "错误信息", name = "_e")
    @JsonProperty("_e")
    private String _e;
    /**
     * 数据
     */
    @ApiModelProperty(value = "数据", name = "d")
    @JsonProperty("d")
    private T d;

    /**
     * 设置异常
     * @param ex
     * @return
     */
    public SendResponse SetException(Exception ex)
    {
        this.m = 0;
        this._e = ex.getMessage();
        return this;
    }

    /**
     * 设置异常
     * @param message
     * @return
     */
    public SendResponse SetException(String message)
    {
        this.m = 0;
        this._e = message;
        return this;
    }

    /**
     * 无参构造函数
     */
    public SendResponse() {
        this.m = 1;
    }
    public SendResponse(T data) {
        this.m = 1;
        this.d=data;
    }
    public int getCode() {
        return this.m;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return this._e;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public int getM() {
        return m;
    }

    public void setM(int m) {
        this.m = m;
    }

    public String get_e() {
        return _e;
    }

    public void set_e(String _e) {
        this._e = _e;
    }

    public T getD() {
        return d;
    }

    public void setD(T d) {
        this.d = d;
    }
}
