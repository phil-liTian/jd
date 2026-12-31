package com.jd.paas.custom.service.contract.request;


import com.jd.paas.custom.service.contract.base.mq.MQActivityTicketRefundNotifyRequest;

public class CYDYCMQActivityTicketRefundNotifyRequest extends MQActivityTicketRefundNotifyRequest {
    private Long categoryID;
    private Long subCategoryID;

    public Long getSubCategoryID() {
        return subCategoryID;
    }

    public void setSubCategoryID(Long subCategoryID) {
        this.subCategoryID = subCategoryID;
    }

    public Long getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Long categoryID) {
        this.categoryID = categoryID;
    }
}
