package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public class DiscountBaseResponse<T> {

    /**
     * code
     */
    @JsonProperty("m")
    private   int code ;

    /**
     * data
     */
    @JsonProperty("d")
    private  T data ;

    /**
     * message
     */
    @JsonProperty("e")
    private  String message ;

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
