package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.paas.custom.common.exception.BizException;

public class UserBaseResponse<T> {
    @JsonProperty("m")
    private int code;
    @JsonProperty("d")
    private T data;
    @JsonProperty("e")
    private String message;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public T getData() {
        return data;
    }

    public T getValidateData(){
        success();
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

    public Boolean success(){
        if(code==1){
            return true;
        }
        throw new BizException(code,message);
    }

}
