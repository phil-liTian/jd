package com.jd.mallcoo.pojo.mysql.photobonus.biz;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.annotation.JsonIgnoreProperties;

import java.math.BigDecimal;
import java.util.List;

/** Doris 订单最终识别结果中评测集导入所需的字段。 */
@JsonIgnoreProperties(ignoreUnknown = true)
public class ReceiptInfo {
    @JsonProperty("shop_info")
    private List<ShopInfo> shopInfo;
    @JsonProperty("shop_branch")
    private String shopBranch;
    @JsonProperty("amount")
    private BigDecimal amount;
    @JsonProperty("serial_no")
    private String serialNo;
    @JsonProperty("trade_date_only")
    private String tradeDateOnly;
    @JsonProperty("trade_time_only")
    private String tradeTimeOnly;
    @JsonProperty("payment")
    private String payment;
    @JsonProperty("due_amount")
    private String dueAmount;

    public List<ShopInfo> getShopInfo() { return shopInfo; }
    public void setShopInfo(List<ShopInfo> shopInfo) { this.shopInfo = shopInfo; }
    public String getShopBranch() { return shopBranch; }
    public void setShopBranch(String shopBranch) { this.shopBranch = shopBranch; }
    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }
    public String getSerialNo() { return serialNo; }
    public void setSerialNo(String serialNo) { this.serialNo = serialNo; }
    public String getTradeDateOnly() { return tradeDateOnly; }
    public void setTradeDateOnly(String tradeDateOnly) { this.tradeDateOnly = tradeDateOnly; }
    public String getTradeTimeOnly() { return tradeTimeOnly; }
    public void setTradeTimeOnly(String tradeTimeOnly) { this.tradeTimeOnly = tradeTimeOnly; }
    public String getPayment() { return payment; }
    public void setPayment(String payment) { this.payment = payment; }
    public String getDueAmount() { return dueAmount; }
    public void setDueAmount(String dueAmount) { this.dueAmount = dueAmount; }
}
