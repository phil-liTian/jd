package com.jd.mallcoo.invitelease.service.core.client.game.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 发送用户机会信息
 */
public class SendUserChance {
    
    @JsonProperty("UserID")
    private long userId;

    //
    // 摘要:
    //     发放抽奖机会集合
    @JsonProperty("SendUserChanceItems")
    private List<SendUserChanceItem> sendUserChanceItems;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public List<SendUserChanceItem> getSendUserChanceItems() {
        return sendUserChanceItems;
    }

    public void setSendUserChanceItems(List<SendUserChanceItem> sendUserChanceItems) {
        this.sendUserChanceItems = sendUserChanceItems;
    }
}