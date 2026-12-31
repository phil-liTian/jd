package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.sms;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 */
public class SmsBalanceParam {
    /**
     * 供应商
     */
    @JsonProperty("Supplier")
    private String supplier ;
    /**
     * 账号
     */
    @JsonProperty("Account")
    private String account ;
    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password ;
    /**
     * token
     */
    @JsonProperty("Token")
    private String token ;
    /**
     * 其他
     */
    @JsonProperty("Other")
    private String other ;

    public SmsBalanceParam(String supplier, String account, String password) {
        this.supplier = supplier;
        this.account = account;
        this.password = password;
    }

    public SmsBalanceParam() {
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getAccount() {
        return account;
    }

    public void setAccount(String account) {
        this.account = account;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }
}
