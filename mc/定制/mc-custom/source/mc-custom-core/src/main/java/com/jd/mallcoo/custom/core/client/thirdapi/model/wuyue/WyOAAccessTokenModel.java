package com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue;

/**
 * @author : penghaiqing3
 * @date : 2023/1/10 17:12
 * @desc : 文件描述
 */
public class WyOAAccessTokenModel {
    private String accessToken;

    private Long expire;

    public String getAccessToken() {
        return accessToken;
    }

    public void setAccessToken(String accessToken) {
        this.accessToken = accessToken;
    }

    public Long getExpire() {
        return expire;
    }

    public void setExpire(Long expire) {
        this.expire = expire;
    }
}
