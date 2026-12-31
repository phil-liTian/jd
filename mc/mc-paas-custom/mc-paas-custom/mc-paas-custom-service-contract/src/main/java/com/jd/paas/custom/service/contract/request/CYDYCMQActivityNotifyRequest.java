package com.jd.paas.custom.service.contract.request;


import com.jd.paas.custom.service.contract.base.mq.MQActivityNotifyRequest;

public class CYDYCMQActivityNotifyRequest extends MQActivityNotifyRequest {

    private Long mTLcategoryID;
    private Long mTLsubCategoryID;

    public Long getmTLcategoryID() {
        return mTLcategoryID;
    }

    public void setmTLcategoryID(Long mTLcategoryID) {
        this.mTLcategoryID = mTLcategoryID;
    }

    public Long getmTLsubCategoryID() {
        return mTLsubCategoryID;
    }

    public void setmTLsubCategoryID(Long mTLsubCategoryID) {
        this.mTLsubCategoryID = mTLsubCategoryID;
    }
}
