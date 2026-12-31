package com.jd.mallcoo.open.contract.openapi.res.entity;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

@JsonInclude(JsonInclude.Include.ALWAYS)
public class OpenApiResponse {

    /**
     * 状态码
     */
    @JsonProperty("Code")
    private int code;

    /**
     * 返回状态描述
     */
    @JsonProperty("Message")
    private String message;

    /**
     * 返回数据
     */
    @JsonProperty("Data")
    private Object data;

    public static OpenApiResponse Create(BizCodeEnum code) {
        var result = new OpenApiResponse(code.getCode(), code.getDesc());
        return result;
    }


    public static OpenApiResponse Success(Object data) {
        OpenApiResponse result = new OpenApiResponse(BizCodeEnum.SUCCESS.getCode(), BizCodeEnum.SUCCESS.getDesc(), data);
        result.setData(data);
        return result;
    }

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Object getData() {
        return data;
    }

    public void setData(Object data) {
        this.data = data;
    }

    public OpenApiResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public OpenApiResponse(int code, String message, Object data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    public OpenApiResponse() {

    }

    @Override
    public String toString() {
        return "OpenApiResponse{" +
                "code=" + code +
                ", message='" + message + '\'' +
                ", data='" + data + '\'' +
                '}';
    }
}
