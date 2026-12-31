package com.jd.mallcoo.crm.message.model;

/**
 * 短信消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class SmsMsg extends BaseMsg {
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 短信内容
     */
    private String content;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
