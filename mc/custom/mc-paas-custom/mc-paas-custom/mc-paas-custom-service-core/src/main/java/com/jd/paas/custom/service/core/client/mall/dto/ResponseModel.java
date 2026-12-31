package com.jd.paas.custom.service.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.paas.custom.common.exception.BizException;

public class ResponseModel<T> {
    @JsonProperty("m")
    private Integer code;
    @JsonProperty("d")
    private T data;
    @JsonProperty("e")
    private String message;
    public boolean success(){
        return code==1;
    }

    public  T getValidateData(){
        if(success()){
            return  data;
        }
        throw new BizException(code,message);
    }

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
}
