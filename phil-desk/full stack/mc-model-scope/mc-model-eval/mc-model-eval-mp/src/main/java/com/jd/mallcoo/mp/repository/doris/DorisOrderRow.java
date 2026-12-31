package com.jd.mallcoo.mp.repository.doris;

/** Doris 联表查询的原始结果。 */
public class DorisOrderRow {
    private Long orderId;
    private String imageUrl;
    private String receiptInfoJson;

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public String getReceiptInfoJson() { return receiptInfoJson; }
    public void setReceiptInfoJson(String receiptInfoJson) { this.receiptInfoJson = receiptInfoJson; }
}
