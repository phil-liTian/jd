package com.jd.mallcoo.pojo.mysql.photobonus.biz;

/** Doris 订单与第一条订单明细联查得到的人工评测样本。 */
public class DorisOrderSample {
    private Long orderId;
    private String imageUrl;
    private ReceiptInfo receiptInfo;

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public ReceiptInfo getReceiptInfo() { return receiptInfo; }
    public void setReceiptInfo(ReceiptInfo receiptInfo) { this.receiptInfo = receiptInfo; }
}
