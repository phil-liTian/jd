package com.jd.mallcoo.service.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;

/**
 * 接口结果返回
 */
@ApiModel("接口结果返回")
public class OpenAPIResponse<T>  {
    /**
     * 返回状态
     */
    @ApiModelProperty(value = "返回状态（ClientCode_OpenAPI枚举）", required = false)
    private int Code;

    /**
     * 返回数据
     */
    @ApiModelProperty(value = "返回数据", required = false)
    private T Data;

    /**
     * 返回状态描述
     */
    @ApiModelProperty(value = "返回状态描述", required = false)
    private String Message;

    /**
     * 构造函数
     */
    public OpenAPIResponse() {
        this.Code = ClientCode_OpenAPI.Success.getCode();
        this.Message = ClientCode_OpenAPI.Success.getDesc();
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public T getData() {
        return Data;
    }

    public void setData(T data) {
        Data = data;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    /**
     * 设置失败结果
     * @param code
     * @param msg
     * @return
     */
    public OpenAPIResponse<T> setFail(ClientCode_OpenAPI code, String msg) {
        this.Code = code.getCode();
        if (msg == null || msg.trim().isEmpty()) {
            this.Message = code.getDesc();
        } else {
            this.Message = msg;
        }
        return this;
    }
}
