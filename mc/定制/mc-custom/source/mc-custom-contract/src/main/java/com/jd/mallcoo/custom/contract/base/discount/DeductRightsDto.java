package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public  class DeductRightsDto {
    @JsonProperty("OrderRecord")
    private String orderRecord ;

    @JsonProperty("IsSuc")
    private boolean hasSuc ;

    @JsonProperty("Msg")
    private String msg ;

    @JsonProperty("RightsID")
    private String rightsId ;

    @JsonProperty("ExtendFields")
    private String extendFields ;

    public String getOrderRecord() {
        return orderRecord;
    }

    public void setOrderRecord(String orderRecord) {
        this.orderRecord = orderRecord;
    }

    public boolean isHasSuc() {
        return hasSuc;
    }

    public void setHasSuc(boolean hasSuc) {
        this.hasSuc = hasSuc;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public String getRightsId() {
        return rightsId;
    }

    public void setRightsId(String rightsId) {
        this.rightsId = rightsId;
    }

    public String getExtendFields() {
        return extendFields;
    }

    public void setExtendFields(String extendFields) {
        this.extendFields = extendFields;
    }
}
