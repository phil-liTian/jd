package com.jd.mallcoo.invoicecenter.service.contract.request;

/**
 * @author : penghaiqing3
 * @date : 2023/12/26 11:19
 * @desc : 邮件发送结果
 */
public class MailSendResultRequest {
    /**
     * 是否发送成功
     */
    private boolean isSendSuccess;

    /**
     * 是否需要重试
     */
    private boolean isNeedRetry;

    /**
     * 错误消息
     */
    private String errMsg;

    /**
     * 来源单号
     */
    private String orderNo;

    public boolean isSendSuccess() {
        return isSendSuccess;
    }

    public void setSendSuccess(boolean sendSuccess) {
        isSendSuccess = sendSuccess;
    }

    public boolean isNeedRetry() {
        return isNeedRetry;
    }

    public void setNeedRetry(boolean needRetry) {
        isNeedRetry = needRetry;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
