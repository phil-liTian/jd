package com.jd.mallcoo.custom.contract.request.xingheCZK;

/**
 * 退货订单查询接口
 */
public class QueryIprfByOrderIdRequest {
    private Long mallId;
    /**
     * 原交易订单号
     */
    private String orderId;
    /**
     * 原消费流水号
     */
    private String txnId;
    /**
     * 门店编号
     */
    private String merchantNo;
    /**
     * 沃尔玛门店号
     */
    private String branchId;
    /**
     * 操作员代码
     */
    private String userId;
    /**
     * 商户号
     */
    private String issuerId;
    /**
     * 退货请求号
     */
    private String requestNo;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getTxnId() {
        return txnId;
    }

    public void setTxnId(String txnId) {
        this.txnId = txnId;
    }

    public String getMerchantNo() {
        return merchantNo;
    }

    public void setMerchantNo(String merchantNo) {
        this.merchantNo = merchantNo;
    }

    public String getBranchId() {
        return branchId;
    }

    public void setBranchId(String branchId) {
        this.branchId = branchId;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getIssuerId() {
        return issuerId;
    }

    public void setIssuerId(String issuerId) {
        this.issuerId = issuerId;
    }

    public String getRequestNo() {
        return requestNo;
    }

    public void setRequestNo(String requestNo) {
        this.requestNo = requestNo;
    }
}
