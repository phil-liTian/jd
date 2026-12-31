package com.jd.mallcoo.custom.contract.request.unlicensed;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * 入场请求
 * 
 * @author mallcoo
 */
public class EntryRequest extends BaseMallIDRequest {

    /**
     * 用户ID
     */
    private String openId;


    /**
     * 入场通道
     */
    private Integer channelId;

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public Integer getChannelId() {
        return channelId;
    }

    public void setChannelId(Integer channelId) {
        this.channelId = channelId;
    }
}