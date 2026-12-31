package com.jd.mallcoo.custom.contract.response.xingheCZK;

public class BarcodeCreationRes extends XingHeBaseRes{

    /**
     * 条码信息，生成的条码字符表示
     */
    private String qrCode;

    /**
     * 条码有效期，单位为秒
     */
    private int expires;

    /**
     * 条码允许消费金额，单位元
     */
    private String totalAmount;

    /**
     * 条码图片URL
     */
    private String url;


    public String getQrCode() {
        return qrCode;
    }

    public void setQrCode(String qrCode) {
        this.qrCode = qrCode;
    }

    public int getExpires() {
        return expires;
    }

    public void setExpires(int expires) {
        this.expires = expires;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
