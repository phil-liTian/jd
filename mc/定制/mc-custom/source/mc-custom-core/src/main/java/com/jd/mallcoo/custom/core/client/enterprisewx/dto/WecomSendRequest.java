package com.jd.mallcoo.custom.core.client.enterprisewx.dto;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 13:03
 * @desc : 文件描述
 */
public class WecomSendRequest {
    /**
     * mallId
     */
    private Long mallId;

    /**
     * 消息类型：文本消息：'text',文本卡片消息：'textcard'
     */
    private String msgType;

    /**
     * 文本内容
     */
    private TextDto text;

    /**
     * 卡片内容
     */
    private TextCardDto textCard;

    /**
     * 客户经理ID列表
     */
    private List<String> toUsers;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMsgType() {
        return msgType;
    }

    public void setMsgType(String msgType) {
        this.msgType = msgType;
    }

    public TextDto getText() {
        return text;
    }

    public void setText(TextDto text) {
        this.text = text;
    }

    public TextCardDto getTextCard() {
        return textCard;
    }

    public void setTextCard(TextCardDto textCard) {
        this.textCard = textCard;
    }

    public List<String> getToUsers() {
        return toUsers;
    }

    public void setToUsers(List<String> toUsers) {
        this.toUsers = toUsers;
    }
}
