package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import java.util.List;

/**
 * 带enterId的小票营销结果请求类
 */
public class GetReceiptMarketingRequestWithEnterId implements ICustomValidate {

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

    /**
     * 录入ID
     */
    private String enterId;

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

    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
    }

    @Override
    public String validate() {
        return null;
    }
}