package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class BonusCModel {
    @JsonProperty("TotleBonus")
    private double totleBonus;

    //
    // 摘要:
    //     支付是否需要密码（按商场走，不同商场配置不同）
    @JsonProperty("IsNeedPwd")
    private boolean isNeedPwd;

    public double getTotleBonus() {
        return totleBonus;
    }

    public void setTotleBonus(double totleBonus) {
        this.totleBonus = totleBonus;
    }

    public boolean isNeedPwd() {
        return isNeedPwd;
    }

    public void setNeedPwd(boolean needPwd) {
        isNeedPwd = needPwd;
    }
}
