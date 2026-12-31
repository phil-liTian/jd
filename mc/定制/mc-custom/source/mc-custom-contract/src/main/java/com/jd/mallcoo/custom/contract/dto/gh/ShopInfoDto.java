package com.jd.mallcoo.custom.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-14
 */
public class ShopInfoDto {
    /**
     * 商户id
     */
    @JsonProperty("ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;
    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    private String shopName;
    /**
     * ”0”(停⽤), “1”(启⽤)
     */
    @JsonProperty("Status")
    private int  status;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
