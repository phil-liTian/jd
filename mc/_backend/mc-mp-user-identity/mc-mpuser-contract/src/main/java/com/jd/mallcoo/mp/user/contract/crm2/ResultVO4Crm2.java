package com.jd.mallcoo.mp.user.contract.crm2;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ResultVO4Crm2<T> {
    /**
     * 状态码，比如1代表响应成功
     */
    @JsonProperty("Code")
    public Integer code = 1;
    /**
     * 响应信息，用来说明响应情况
     */
    @JsonProperty("Message")
    public String msg;
    /**
     * 响应的具体数据
     */
    @JsonProperty("Data")
    public T data;

    public ResultVO4Crm2() {

    }

    public ResultVO4Crm2(T data) {
        this(1, "success", data);
    }

    public ResultVO4Crm2(int code, String msg) {
        this.code = code;
        this.msg = msg;
    }

    public ResultVO4Crm2(int code, String msg, T data) {
        this.code = code;
        this.msg = msg;
        this.data = data;
    }
}
