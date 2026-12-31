package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 18:00
 * @desc : 文件描述
 */
public class RegisterNotifyModel {
    @JsonProperty("issuccess")
    public boolean issuccess;

    @JsonProperty("msg")
    public String msg;

    @JsonProperty("content")
    public CompanyNotifyModel content;

    @JsonProperty("res")
    public PTRegisterNotifyResult res;

    public static class CompanyNotifyModel {
        @JsonProperty("taxpayerNum")
        public String taxpayerNum;

        @JsonProperty("enterpriseName")
        public String enterpriseName;

        @JsonProperty("platformCode")
        public String platformCode;

        @JsonProperty("registrationCode")
        public String registrationCode;

        @JsonProperty("authorizationCode")
        public String authorizationCode;
    }
}
