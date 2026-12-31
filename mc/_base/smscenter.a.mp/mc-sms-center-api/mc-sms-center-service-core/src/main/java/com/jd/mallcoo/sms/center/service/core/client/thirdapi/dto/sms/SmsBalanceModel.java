package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.sms;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 */
public class SmsBalanceModel {
    /**
     * 余额
     */
    @JsonProperty("Balance")
    private String balance ;

    /**
     * 剩余条数
     */
    @JsonProperty("Number")
    private String number ;

    public String getBalance() {
        return balance;
    }

    public void setBalance(String balance) {
        this.balance = balance;
    }

    public String getNumber() {
        return number;
    }

    public void setNumber(String number) {
        this.number = number;
    }
}
