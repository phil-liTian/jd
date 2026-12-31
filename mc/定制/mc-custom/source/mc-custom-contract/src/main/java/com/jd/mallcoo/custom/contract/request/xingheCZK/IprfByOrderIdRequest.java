package com.jd.mallcoo.custom.contract.request.xingheCZK;

/**
 * 订单号退货接口
 */
public class IprfByOrderIdRequest {
    private Long mallId;
    /**
     * 交易订单号
     */
    private String orderId;
    /**
     * 退货金额
     */
    private String amount;
    /**
     * 分店编号
     */
    private String merchantNo;
    /**
     * 沃尔玛四位门店号
     */
    private String branchId;
    /**
     * 操作员代码
     */
    private String userId;
    private String iprfLevel;
    /**
     * 退货请求号
     */
    private String requestNo;
    /**
     * 终端号
     */
    private String terminal;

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

    public String getAmount() {
        return amount;
    }

    public void setAmount(String amount) {
        this.amount = amount;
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

    public String getIprfLevel() {
        return iprfLevel;
    }

    public void setIprfLevel(String iprfLevel) {
        this.iprfLevel = iprfLevel;
    }

    public String getRequestNo() {
        return requestNo;
    }

    public void setRequestNo(String requestNo) {
        this.requestNo = requestNo;
    }

    public String getTerminal() {
        return terminal;
    }

    public void setTerminal(String terminal) {
        this.terminal = terminal;
    }
}
