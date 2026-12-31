package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public  class RightsDto
{
    @JsonProperty("OrderRecord")
    private String orderRecord;

    @JsonProperty("RightsID")
    private String rightsId;

    @JsonProperty("RightsName")
    private String rightsName;

    @JsonProperty("RightsType")
    private int rightsType;

    @JsonProperty("Amount")
    private int amount;

    @JsonProperty("Minutes")
    private int minutes;

    public String getOrderRecord() {
        return orderRecord;
    }

    public void setOrderRecord(String orderRecord) {
        this.orderRecord = orderRecord;
    }

    public String getRightsId() {
        return rightsId;
    }

    public void setRightsId(String rightsId) {
        this.rightsId = rightsId;
    }

    public String getRightsName() {
        return rightsName;
    }

    public void setRightsName(String rightsName) {
        this.rightsName = rightsName;
    }

    public int getRightsType() {
        return rightsType;
    }

    public void setRightsType(int rightsType) {
        this.rightsType = rightsType;
    }

    public int getAmount() {
        return amount;
    }

    public void setAmount(int amount) {
        this.amount = amount;
    }

    public int getMinutes() {
        return minutes;
    }

    public void setMinutes(int minutes) {
        this.minutes = minutes;
    }
}
