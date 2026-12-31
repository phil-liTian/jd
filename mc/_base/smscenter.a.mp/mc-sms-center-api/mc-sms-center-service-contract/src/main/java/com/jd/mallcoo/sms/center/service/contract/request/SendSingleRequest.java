package com.jd.mallcoo.sms.center.service.contract.request;

/**
 * @author liuxiaoqing45
 * @date 2024-12-20
 */
public class SendSingleRequest {
    private  long mallID;

    private int smsType;

    private  int source;

    private String content;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public int getSmsType() {
        return smsType;
    }

    public void setSmsType(int smsType) {
        this.smsType = smsType;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
