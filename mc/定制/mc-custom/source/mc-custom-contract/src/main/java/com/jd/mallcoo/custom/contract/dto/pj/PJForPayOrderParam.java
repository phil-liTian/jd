package com.jd.mallcoo.custom.contract.dto.pj;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;

/**
 * 磐基-函云 外部销售上报入参
 * 字段与 MallCard 适配器 PanJiHanYunService.UploadForPayOrder 的 HyForPayOrderParam 对应
 *
 * @author liupeng
 */
public class PJForPayOrderParam {

    /**
     * 订单类型：销售
     */
    public static final int INVOICE_TYPE_SALE = 0;

    /**
     * 订单类型：退货
     */
    public static final int INVOICE_TYPE_RETURN = 4;

    /**
     * 外部订单号(交易流水号)
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 原单号，退货时必传
     */
    @JsonProperty("OriginalOrderNo")
    private String originalOrderNo;

    /**
     * 订单类型：0 销售，4 退货
     */
    @JsonProperty("InvoiceType")
    private int invoiceType;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 交易时间
     */
    @JsonProperty("PayTime")
    private String payTime;

    /**
     * 实付金额(正数)
     */
    @JsonProperty("Amount")
    private BigDecimal amount;

    /**
     * 折扣金额(正数)
     */
    @JsonProperty("DiscountAmount")
    private BigDecimal discountAmount;

    /**
     * 用券金额(正数)
     */
    @JsonProperty("GiveAmount")
    private BigDecimal giveAmount;

    /**
     * 实付金额中的积分支付部分(正数)
     */
    @JsonProperty("BonusPayAmount")
    private BigDecimal bonusPayAmount;

    /**
     * 收款台，按商户所属街区从商场扩展配置取得
     */
    @JsonProperty("CashDeskNo")
    private String cashDeskNo;

    /**
     * 门店ID，按商户所属街区从商场扩展配置取得
     */
    @JsonProperty("SaleChannel")
    private String saleChannel;

    /**
     * 收款员代码，不传则取商场配置
     */
    @JsonProperty("SalerCode")
    private String salerCode;

    /**
     * 品牌代码，取商户信息中的 ShopCode，用于拼装商品明细(COMMO_CONTENT)
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getOriginalOrderNo() {
        return originalOrderNo;
    }

    public void setOriginalOrderNo(String originalOrderNo) {
        this.originalOrderNo = originalOrderNo;
    }

    public int getInvoiceType() {
        return invoiceType;
    }

    public void setInvoiceType(int invoiceType) {
        this.invoiceType = invoiceType;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPayTime() {
        return payTime;
    }

    public void setPayTime(String payTime) {
        this.payTime = payTime;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public BigDecimal getGiveAmount() {
        return giveAmount;
    }

    public void setGiveAmount(BigDecimal giveAmount) {
        this.giveAmount = giveAmount;
    }

    public BigDecimal getBonusPayAmount() {
        return bonusPayAmount;
    }

    public void setBonusPayAmount(BigDecimal bonusPayAmount) {
        this.bonusPayAmount = bonusPayAmount;
    }

    public String getCashDeskNo() {
        return cashDeskNo;
    }

    public void setCashDeskNo(String cashDeskNo) {
        this.cashDeskNo = cashDeskNo;
    }

    public String getSaleChannel() {
        return saleChannel;
    }

    public void setSaleChannel(String saleChannel) {
        this.saleChannel = saleChannel;
    }

    public String getSalerCode() {
        return salerCode;
    }

    public void setSalerCode(String salerCode) {
        this.salerCode = salerCode;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
