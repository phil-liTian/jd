package com.jd.mallcoo.custom.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

//
// 摘要:
//     根据券模板ID获取其对应商户以及业态基本信息 出参
public class GetShopByCVRIDModel {

    //
    // 摘要:
    //     商场ID
    @JsonProperty(value = "MallID")
    private long mallID;

    //
    // 摘要:
    //     商场名
    @JsonProperty(value = "MallName")
    private String mallName;

    //
    // 摘要:
    //     业态ID
    @JsonProperty(value = "TypeID")
    private long typeID;

    //
    // 摘要:
    //     业态名
    @JsonProperty(value = "TypeName")
    private String typeName;

    //
    // 摘要:
    //     对应商户列表
    @JsonProperty(value = "ShopList")
    private List<GetShopByCVRID_Out> shopList;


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

    public List<GetShopByCVRID_Out> getShopList() {
        return shopList;
    }

    public void setShopList(List<GetShopByCVRID_Out> shopList) {
        this.shopList = shopList;
    }

    //
    // 摘要:
    //     根据券模板ID获取其对应商户以及业态基本信息 实体
    public static class GetShopByCVRID_Out
    {
        //
        // 摘要:
        //     商户ID
        @JsonProperty(value = "ShopID")
        private long shopID;

        //
        // 摘要:
        //     商户名
        @JsonProperty(value = "ShopName")
        private String shopName;

        //
        // 摘要:
        //     商户Logo
        @JsonProperty(value = "Logo")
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
