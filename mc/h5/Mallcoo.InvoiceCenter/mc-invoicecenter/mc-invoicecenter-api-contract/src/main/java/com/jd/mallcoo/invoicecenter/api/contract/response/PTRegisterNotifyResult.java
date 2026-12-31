package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.request.PTRegisterNotifyRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 17:50
 * @desc : 文件描述
 */
public class PTRegisterNotifyResult {

    @JsonProperty("code")
    public String code;
    @JsonProperty("msg")
    public String msg;
    public PTRegisterNotifyResult(){}
    public PTRegisterNotifyResult(String code,String mess){
        this.code = code;
        this.msg = mess;
    }
}
