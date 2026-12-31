package com.jd.mallcoo.custom.contract.response.xingheCZK;

public class GetPresentTxnRes {
    /**
     * 卡名称
     */
    private String cardName;

    /**
     * 卡图标地址
     */
    private String cardPicUrl;

    /**
     * 卡号
     */
    private String cardNo;

    /**
     * 商户号
     */
    private String issuerId;

    /**
     * 赠言
     */
    private String message;

    /**
     * 赠送流水
     */
    private String opeTxnId;

    /**
     * 操作类型
     */
    private String opeType;

    /**
     * 赠送人custseq
     */
    private String operCustSeq;

    /**
     * 赠送人手机号
     */
    private String operMobile;

    /**
     * 赠送人名称
     */
    private String operName;

    /**
     * 接收人custseq
     */
    private String recCustSeq;

    /**
     * 接收人手机号
     */
    private String recMobile;

    /**
     * 接收人名称
     */
    private String recName;

    /**
     * 状态
     */
    private String status;

    /**
     * 创建人
     */
    private String createUser;

    /**
     * 创建时间
     */
    private String createTimestamp;

    /**
     * 更新人
     */
    private String updateUser;

    /**
     * 更新时间
     */
    private String updateTimestamp;

    /**
     * 转增金额 (分)
     */
    private String opeBalance;


    // getters and setters...


    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardPicUrl() {
        return cardPicUrl;
    }

    public void setCardPicUrl(String cardPicUrl) {
        this.cardPicUrl = cardPicUrl;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getIssuerId() {
        return issuerId;
    }

    public void setIssuerId(String issuerId) {
        this.issuerId = issuerId;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getOpeTxnId() {
        return opeTxnId;
    }

    public void setOpeTxnId(String opeTxnId) {
        this.opeTxnId = opeTxnId;
    }

    public String getOpeType() {
        return opeType;
    }

    public void setOpeType(String opeType) {
        this.opeType = opeType;
    }

    public String getOperCustSeq() {
        return operCustSeq;
    }

    public void setOperCustSeq(String operCustSeq) {
        this.operCustSeq = operCustSeq;
    }

    public String getOperMobile() {
        return operMobile;
    }

    public void setOperMobile(String operMobile) {
        this.operMobile = operMobile;
    }

    public String getOperName() {
        return operName;
    }

    public void setOperName(String operName) {
        this.operName = operName;
    }

    public String getRecCustSeq() {
        return recCustSeq;
    }

    public void setRecCustSeq(String recCustSeq) {
        this.recCustSeq = recCustSeq;
    }

    public String getRecMobile() {
        return recMobile;
    }

    public void setRecMobile(String recMobile) {
        this.recMobile = recMobile;
    }

    public String getRecName() {
        return recName;
    }

    public void setRecName(String recName) {
        this.recName = recName;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getCreateUser() {
        return createUser;
    }

    public void setCreateUser(String createUser) {
        this.createUser = createUser;
    }

    public String getCreateTimestamp() {
        return createTimestamp;
    }

    public void setCreateTimestamp(String createTimestamp) {
        this.createTimestamp = createTimestamp;
    }

    public String getUpdateUser() {
        return updateUser;
    }

    public void setUpdateUser(String updateUser) {
        this.updateUser = updateUser;
    }

    public String getUpdateTimestamp() {
        return updateTimestamp;
    }

    public void setUpdateTimestamp(String updateTimestamp) {
        this.updateTimestamp = updateTimestamp;
    }

    public String getOpeBalance() {
        return opeBalance;
    }

    public void setOpeBalance(String opeBalance) {
        this.opeBalance = opeBalance;
    }
}
