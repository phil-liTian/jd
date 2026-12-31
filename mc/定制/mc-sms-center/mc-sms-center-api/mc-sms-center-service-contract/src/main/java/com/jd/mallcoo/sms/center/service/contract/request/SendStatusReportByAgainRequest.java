package com.jd.mallcoo.sms.center.service.contract.request;

/**
 * @author liuxiaoqing45
 * @date 2025/11/27
 */
public class SendStatusReportByAgainRequest extends SendStatusReportRequest{

    /**
     * 用户中心的msgId
     */
    private String msgId;

    /**
     * 重推
     */
    private  boolean rePush;

    public boolean isRePush() {
        return rePush;
    }

    public void setRePush(boolean rePush) {
        this.rePush = rePush;
    }

    public String getMsgId() {
        return msgId;
    }

    public void setMsgId(String msgId) {
        this.msgId = msgId;
    }
}
