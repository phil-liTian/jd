package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GetShopByRuleNoModel {

    //
    // 摘要:
    //     商场ID
    private long mallID;

    //
    // 摘要:
    //     商场名
    private String mallName;

    //
    // 摘要:
    //     业态ID
    private long typeID;

    //
    // 摘要:
    //     业态名
    private String typeName;

    //
    // 摘要:
    //     对应商户列表
    private List<GetCouponShopModel> shopList;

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

    public long getTypeID() {
        return typeID;
    }

    public void setTypeID(long typeID) {
        this.typeID = typeID;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public List<GetCouponShopModel> getShopList() {
        return shopList;
    }

    public void setShopList(List<GetCouponShopModel> shopList) {
        this.shopList = shopList;
    }

    public static class GetCouponShopModel {
        //
        // 摘要:
        //     商户ID
        private long shopID;

        //
        // 摘要:
        //     商户名
        private String shopName;

        //
        // 摘要:
        //     商户Logo
        private String logo;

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

        public String getLogo() {
            return logo;
        }

        public void setLogo(String logo) {
            this.logo = logo;
        }
    }

}
