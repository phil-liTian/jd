package com.jd.mallcoo.custom.core.client.advertise.dto;

/**
 * @Description TODO
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:47
 **/
public class ResponseDTO<T> {

    private Boolean success;

    private Integer code;

    private String message;

    private T obj;

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public T getObj() {
        return obj;
    }

    public void setObj(T obj) {
        this.obj = obj;
    }

}
