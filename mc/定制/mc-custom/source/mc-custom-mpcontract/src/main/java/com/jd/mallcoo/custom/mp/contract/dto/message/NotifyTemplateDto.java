package com.jd.mallcoo.custom.mp.contract.dto.message;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 15:37
 * @desc : 文件描述
 */
public class NotifyTemplateDto {
    /**
     * 通知渠道 1:企业微信
     */
    @ApiModelProperty(value = "通知渠道")
    private Integer channel = 1;

    /**
     * 消息类型
     */
    @ApiModelProperty(value = "消息类型")
    private Integer msgType;

    /**
     * 标题
     */
    @ApiModelProperty(value = "标题")
    private String title;

    /**
     * 发送内容
     */
    @ApiModelProperty(value = "发送内容")
    private String content;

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
}
