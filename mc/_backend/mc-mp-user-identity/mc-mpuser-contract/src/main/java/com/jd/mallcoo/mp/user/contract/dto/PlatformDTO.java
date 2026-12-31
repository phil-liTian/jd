package com.jd.mallcoo.mp.user.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class PlatformDTO {
    /**
     * 商家ID
     */
    @JsonProperty("ShopID")
    private long shopID;

    /**
     * 商家名称
     */
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 商户是否有效
     */
    @JsonProperty("IsShopEffective")
    private boolean shopEffective;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 商场是否有效
     */
    @JsonProperty("IsMallEffective")
    private boolean mallEffective;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private long groupID;

    /**
     * 集团名称
     */
    @JsonProperty("GroupName")
    private String groupName;

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public boolean isShopEffective() {
        return shopEffective;
    }

    public void setShopEffective(boolean shopEffective) {
        this.shopEffective = shopEffective;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public boolean isMallEffective() {
        return mallEffective;
    }

    public void setMallEffective(boolean mallEffective) {
        this.mallEffective = mallEffective;
    }

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }
}
