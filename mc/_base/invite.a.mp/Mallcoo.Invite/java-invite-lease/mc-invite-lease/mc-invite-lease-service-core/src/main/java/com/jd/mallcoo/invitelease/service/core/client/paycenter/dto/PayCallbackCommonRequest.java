package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class PayCallbackCommonRequest {
    /**
     * 回传信息"notifyStr": "POCC202311101757280388205795##7##{支付返回值}",
     */
    private String notifyStr;

    /**
     * "channel": "64"，固定写一个值
     */
    private String channel;

    public String getNotifyStr() {
        return notifyStr;
    }

    public void setNotifyStr(String notifyStr) {
        this.notifyStr = notifyStr;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }
}
