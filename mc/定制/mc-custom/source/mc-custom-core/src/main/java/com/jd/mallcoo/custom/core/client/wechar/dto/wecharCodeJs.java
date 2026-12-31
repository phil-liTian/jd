package com.jd.mallcoo.custom.core.client.wechar.dto;

/**
 * 通过code获取用户信息
 */
public class wecharCodeJs {
    public wecharCodeJs(String appid, String secret,String js_code) {
        this.appid = appid;
        this.secret = secret;
        this.js_code=js_code;
    }

    /**
     * Appid
     */
    private String appid;
    /**
     * 小程序 appSecret
     */
    private String secret;
    /**
     * 登录时获取的 code
     */
    private String js_code;
    /**
     * 授权类型，此处只需填写 authorization_code
     */
    private String grant_type="authorization_code";


    public String getAppid() {
        return appid;
    }

    public void setAppid(String appid) {
        this.appid = appid;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String secret) {
        this.secret = secret;
    }

    public String getJs_code() {
        return js_code;
    }

    public void setJs_code(String js_code) {
        this.js_code = js_code;
    }

    public String getGrant_type() {
        return grant_type;
    }

    public void setGrant_type(String grant_type) {
        this.grant_type = grant_type;
    }
}
