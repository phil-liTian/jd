package com.jd.mallcoo.invitelease.service.core.client.paycenter;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.common.exception.BizException;

public class PaymentBaseResponse<T> {
    @JsonProperty("Code")
    private int code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
    private String message;

    public int getCode() {
        return code;
    }
    public T getValidateData(){
        success();
        return data;
    }
    public Boolean success(){
        if(code==1){
            return true;
        }
        throw new BizException(code,message);
    }

    public void setCode(int code) {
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
