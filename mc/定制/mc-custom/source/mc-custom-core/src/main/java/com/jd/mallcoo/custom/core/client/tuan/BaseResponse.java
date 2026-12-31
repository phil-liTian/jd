package com.jd.mallcoo.custom.core.client.tuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.exception.BizException;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class BaseResponse <T> {
    @JsonProperty("m")
    private int code;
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