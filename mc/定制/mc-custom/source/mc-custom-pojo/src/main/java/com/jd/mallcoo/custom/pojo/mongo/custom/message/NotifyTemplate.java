package com.jd.mallcoo.custom.pojo.mongo.custom.message;

import com.jd.mallcoo.custom.common.enums.message.ChannelEnum;
import com.jd.mallcoo.custom.common.enums.message.MsgTypeEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:17
 * @desc : 通知模板
 */
public class NotifyTemplate {
    /**
     * 通知渠道 1:企业微信
     */
    private Integer channel = ChannelEnum.WeCom.getCode();

    /**
     * 消息类型
     */
    private Integer msgType = MsgTypeEnum.Text.getCode();

    /**
     * 标题
     */
    private String title;

    /**
     * 发送内容
     */
    private String content;

    /**
     * 跳转地址
     */
    private String url;

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public Integer getMsgType() {
        return msgType;
    }

    public void setMsgType(Integer msgType) {
        this.msgType = msgType;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
