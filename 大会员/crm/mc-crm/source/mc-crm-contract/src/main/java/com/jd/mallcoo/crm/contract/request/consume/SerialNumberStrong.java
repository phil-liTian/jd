package com.jd.mallcoo.crm.contract.request.consume;

public class SerialNumberStrong {
    /**
     * 项目Id
     */
    private Long projectId;
    /**
     * 商户ID ShopID和ShopCode必须填写一个
     */
    private Long shopId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    /**
     * 第三方商户编号 ShopID和ShopCode必须填写一个
     */
    private String shopCode;
    /**
     * 交易单号
     */
    private String tradeNo;
}
