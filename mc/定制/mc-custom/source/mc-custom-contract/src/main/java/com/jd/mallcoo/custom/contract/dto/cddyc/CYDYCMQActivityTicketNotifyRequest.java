package com.jd.mallcoo.custom.contract.dto.cddyc;

import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketNotifyRequest;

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
