package com.jd.mallcoo.custom.contract.dto.cddyc;

import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketRefundNotifyRequest;

public class CYDYCMQActivityTicketRefundNotifyRequest  extends MQActivityTicketRefundNotifyRequest {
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
