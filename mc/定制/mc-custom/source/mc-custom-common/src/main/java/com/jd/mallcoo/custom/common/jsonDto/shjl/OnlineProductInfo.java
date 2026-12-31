package com.jd.mallcoo.custom.common.jsonDto.shjl;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/4/18
 * @description：
 */
public class OnlineProductInfo implements Serializable {

    private String channelName;

    private String productCode;

    private Long productId;

    private String productName;

    private Long shopId;

    private String shopName;

    private String statusName;

    private List<ProductSkus> productSkus;

    public static class ProductSkus {

        @JsonProperty("Points")
        private Long points;

        @JsonProperty("Price")
        private Double price;

        @JsonProperty("PropertyValueIds")
        private String propertyValueIds;

        @JsonProperty("PropertyValueNames")
        private String propertyValueNames;

        @JsonProperty("StoreCount")
        private Long storeCount;

        public Long getPoints() {
            return points;
        }

        public void setPoints(Long points) {
            this.points = points;
        }

        public Double getPrice() {
            return price;
        }

        public void setPrice(Double price) {
            this.price = price;
        }

        public String getPropertyValueIds() {
            return propertyValueIds;
        }

        public void setPropertyValueIds(String propertyValueIds) {
            this.propertyValueIds = propertyValueIds;
        }

        public String getPropertyValueNames() {
            return propertyValueNames;
        }

        public void setPropertyValueNames(String propertyValueNames) {
            this.propertyValueNames = propertyValueNames;
        }

        public Long getStoreCount() {
            return storeCount;
        }

        public void setStoreCount(Long storeCount) {
            this.storeCount = storeCount;
        }
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    public Long getProductId() {
        return productId;
    }

    public void setProductId(Long productId) {
        this.productId = productId;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getStatusName() {
        return statusName;
    }

    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }

    public List<ProductSkus> getProductSkus() {
        return productSkus;
    }

    public void setProductSkus(List<ProductSkus> productSkus) {
        this.productSkus = productSkus;
    }
}
