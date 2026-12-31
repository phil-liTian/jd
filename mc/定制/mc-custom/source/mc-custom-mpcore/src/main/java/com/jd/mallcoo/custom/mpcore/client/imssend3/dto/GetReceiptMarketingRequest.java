package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import java.util.List;

public class GetReceiptMarketingRequest implements ICustomValidate {

    private long mallID;

    /**
     * 活动编号
     */
    private String activityNumber;

    /**
     * 用户id
     */
    private long userID;

    /**
     * 交易id
     */
    private List<String> transactionIds;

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

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public List<String> getTransactionIds() {
        return transactionIds;
    }

    public void setTransactionIds(List<String> transactionIds) {
        this.transactionIds = transactionIds;
    }

    @Override
    public String validate() {
        return null;
    }
}