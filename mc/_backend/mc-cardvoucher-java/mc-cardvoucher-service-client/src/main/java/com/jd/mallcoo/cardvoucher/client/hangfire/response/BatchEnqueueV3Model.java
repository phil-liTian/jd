package com.jd.mallcoo.cardvoucher.client.hangfire.response;


import com.jd.mallcoo.cardvoucher.client.hangfire.entity.BatchEnqueueInfoOut;

/**
 * @author gelian
 * @date 2022/7/12
 */
public class BatchEnqueueV3Model {
    private boolean isSuccess;

    private String exception;

    private BatchEnqueueInfoOut request;

    public boolean getIsSuccess() {
        return this.isSuccess;
    }

    public void setIsSuccess(boolean success) {
        this.isSuccess = success;
    }

    public String getException() {
        return this.exception;
    }

    public void setException(String exception) {
        this.exception = exception;
    }

    public BatchEnqueueInfoOut getRequest() {
        return this.request;
    }

    public void setRequest(BatchEnqueueInfoOut request) {
        this.request = request;
    }
}
