package com.jd.mallcoo.open.contract.proxy.request;

public class GetShopInfoRequest {

    /**
     * 是否忽略状态
     */
    private Boolean isIgoredStatus;

    /**
     * 商家主数据ID
     */
    private String mainId;

    /**
     * 商场Id
     */
    private Long mallId;

    /**
     * 商家编号
     */
    private String shopCode;

    /**
     * 商户Id
     */
    private Long shopId;

    public Boolean getIsIgoredStatus() {
        return isIgoredStatus;
    }

    public void setIsIgoredStatus(Boolean igoredStatus) {
        isIgoredStatus = igoredStatus;
    }

    public String getMainId() {
        return mainId;
    }

    public void setMainId(String mainId) {
        this.mainId = mainId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
