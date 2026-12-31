package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class MultiChannelCardConsumePara extends XingHeBasePara{

    @ApiModelProperty(value = "默认为空，需要校验密码，Y-不校验密码，N-校验密码，空-校验密码", name = "IsWithoutPaypwd")
    @JsonProperty("IsWithoutPaypwd")
    private String isWithoutPaypwd = "Y";

    @ApiModelProperty(value = "是否支持部分消费Y/N。部分消费参数为Y时需要谨慎，当卡余额不足时，接口也会返回消费成功。仅限某些特定场合使用。", name = "IsPartConsume")
    @JsonProperty("IsPartConsume")
    private String isPartConsume = "N";

    @ApiModelProperty(value = "订单号", name = "BillNo")
    @JsonProperty("BillNo")
    private String billNo;

    @ApiModelProperty(value = "支付总金额，单位：元", name = "TotalAmount")
    @JsonProperty("TotalAmount")
    private String totalAmount;

    @ApiModelProperty(value = "交易日期，格式：YYYYMMDD", name = "TxnDate")
    @JsonProperty("TxnDate")
    private String txnDate;

    @ApiModelProperty(value = "交易时间，格式：hhmmss", name = "TxnTime")
    @JsonProperty("TxnTime")
    private String txnTime;

    @ApiModelProperty(value = "多卡号以-分割", name = "CardNos")
    @JsonProperty("CardNos")
    private String cardNos;

    @ApiModelProperty(value = "门店号", name = "MerId")
    @JsonProperty("MerId")
    private String merId;

    @ApiModelProperty(value = "终端号", name = "Terminal")
    @JsonProperty("Terminal")
    private String terminal;

    @ApiModelProperty(value = "商品消费渠道", name = "BuyChannel")
    @JsonProperty("BuyChannel")
    private String buyChannel;

    @ApiModelProperty(value = "操作渠道", name = "Source")
    @JsonProperty("Source")
    private String source;

    @ApiModelProperty(value = "支付网关流水号", name = "TranId")
    @JsonProperty("TranId")
    private String tranId;

    public String getIsWithoutPaypwd() {
        return isWithoutPaypwd;
    }

    public void setIsWithoutPaypwd(String isWithoutPaypwd) {
        this.isWithoutPaypwd = isWithoutPaypwd;
    }

    public String getIsPartConsume() {
        return isPartConsume;
    }

    public void setIsPartConsume(String isPartConsume) {
        this.isPartConsume = isPartConsume;
    }

    public String getBillNo() {
        return billNo;
    }

    public void setBillNo(String billNo) {
        this.billNo = billNo;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getTxnDate() {
        return txnDate;
    }

    public void setTxnDate(String txnDate) {
        this.txnDate = txnDate;
    }

    public String getTxnTime() {
        return txnTime;
    }

    public void setTxnTime(String txnTime) {
        this.txnTime = txnTime;
    }

    public String getCardNos() {
        return cardNos;
    }

    public void setCardNos(String cardNos) {
        this.cardNos = cardNos;
    }

    public String getMerId() {
        return merId;
    }

    public void setMerId(String merId) {
        this.merId = merId;
    }

    public String getTerminal() {
        return terminal;
    }

    public void setTerminal(String terminal) {
        this.terminal = terminal;
    }

    public String getBuyChannel() {
        return buyChannel;
    }

    public void setBuyChannel(String buyChannel) {
        this.buyChannel = buyChannel;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }

    public String getTranId() {
        return tranId;
    }

    public void setTranId(String tranId) {
        this.tranId = tranId;
    }
}
