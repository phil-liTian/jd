package com.jd.mallcoo.custom.contract.response.htkj;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 14:38
 * @Desc 点餐系统所有的台桌
 */
public class HTKJTokenRes {
    /**
     * 响应码
     */
    @JsonProperty("code")
    private Integer code;

    /**
     * 响应数据
     */
    @JsonProperty("data")
    private HTKJTokenResult data;

    /**
     * 响应消息
     */
    @JsonProperty("info")
    private String info;

    public static class HTKJTokenResult {

        @JsonProperty("token")
        private String token;

        @JsonProperty("expHours")
        private Integer expHours;

        public String getToken() {
            return token;
        }

        public void setToken(String token) {
            this.token = token;
        }

        public Integer getExpHours() {
            return expHours;
        }

        public void setExpHours(Integer expHours) {
            this.expHours = expHours;
        }
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }


    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }

    public HTKJTokenResult getData() {
        return data;
    }

    public void setData(HTKJTokenResult data) {
        this.data = data;
    }
}



