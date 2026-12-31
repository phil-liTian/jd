package com.jd.mallcoo.custom.mpcore.client.imssend3.dto;

public class ReceiptMarketingResultDTO {

    /**
     *交易ID
     */
    private String transactionId;

    /**
     *状态
     * 1：营销成功
     * 2：营销失败
     * 3：累计中
     * 4：未返回
     * 0：保存失败
     */
    private Integer status;

    /**
     *内容
     */
    private String message;

    /**
     *计划id
     */
    private long planID;



    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public long getPlanID() {
        return planID;
    }

    public void setPlanID(long planID) {
        this.planID = planID;
    }
}
