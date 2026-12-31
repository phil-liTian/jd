package com.jd.mallcoo.tuan.common.utils;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;

import java.util.List;
import java.util.Map;

/**
 * @author zhuanzhiwu
 */
public class ResponseModel<T> {

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
    private String message;
    @JsonProperty("Extension")
    private List<Map<String, String>> extension;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public List<Map<String, String>> getExtension() {
        return extension;
    }

    public void setExtension(List<Map<String, String>> extension) {
        this.extension = extension;
    }

    public ResponseModel() {
        this.code = 1;
    }

    public ResponseModel(Integer code) {
        this.code = code;
    }

    public ResponseModel(CodeEnum codeEnum) {
        this.code = codeEnum.getCode();
        this.message = codeEnum.getDesc();
    }

    public ResponseModel(CodeEnum codeEnum, T data) {
        this.code = codeEnum.getCode();
        this.message = codeEnum.getDesc();
        this.data = data;
    }

    public ResponseModel(Integer code, String message) {
        this.code = code;
        this.message = message;
    }

    public ResponseModel(Integer code, String message, T data) {
        this.code = code;
        this.data = data;
        this.message = message;
    }

    public ResponseModel(Integer code, T data) {
        this.code = code;
        this.data = data;
    }

    public ResponseModel(T data) {
        this.code = 1;
        this.data = data;
    }
}
