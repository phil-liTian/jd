package com.jd.mallcoo.cardvoucher.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class BizResponseModel<T> {

    //
    // 摘要:
    //     业务Code
    @JsonProperty("bizCode")
    public int BizCode;

    //
    // 摘要:
    //     Code描述
    @JsonProperty("msg")
    public String Msg;

    //
    // 摘要:
    //     业务返回实体
    @JsonProperty("data")
    public T Data;

    public int getBizCode() {
        return BizCode;
    }

    public void setBizCode(int bizCode) {
        BizCode = bizCode;
    }

    public String getMsg() {
        return Msg;
    }

    public void setMsg(String msg) {
        Msg = msg;
    }

    public T getData() {
        return Data;
    }

    public void setData(T data) {
        Data = data;
    }
}
