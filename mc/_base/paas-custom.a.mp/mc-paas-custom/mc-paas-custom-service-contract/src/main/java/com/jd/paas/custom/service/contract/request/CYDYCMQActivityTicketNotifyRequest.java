package com.jd.paas.custom.service.contract.request;


import com.jd.paas.custom.service.contract.base.mq.MQActivityTicketNotifyRequest;

public class CYDYCMQActivityTicketNotifyRequest extends MQActivityTicketNotifyRequest {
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
