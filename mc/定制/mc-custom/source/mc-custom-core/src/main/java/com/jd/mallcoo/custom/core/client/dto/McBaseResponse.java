package com.jd.mallcoo.custom.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.exception.BizException;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class McBaseResponse <T> {
    @JsonProperty("Code")
    private int code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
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

    public int getCode() {
        return code;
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
