package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class GetReceiptPlanListRequest implements ICustomValidate {

    private long mallID;

    /**
     * 活动编号
     */
    private String activityNumber;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getActivityNumber() {
        return activityNumber;
    }

    public void setActivityNumber(String activityNumber) {
        this.activityNumber = activityNumber;
    }

    @Override
    public String validate() {
        return null;
    }
}