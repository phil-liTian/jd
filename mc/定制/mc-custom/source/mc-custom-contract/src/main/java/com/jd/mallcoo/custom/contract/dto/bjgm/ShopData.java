package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;
import java.util.Objects;

public class ShopData {
    @JsonIgnore
    @JsonProperty("StoreInfoId")
    private String storeInfoId;
    @JsonIgnore
    @JsonProperty("StoreId")
    private String storeId;
    @JsonProperty("StoreName")
    private String storeName;
    @JsonProperty("EnglishName")
    private String englishName;

    @JsonIgnore
    @JsonProperty("PinYin")
    private String pinYin;
    @JsonProperty("LogoUrl")
    private String logoUrl;
    @JsonProperty("Telephone")
    private String telephone;

    @JsonIgnore
    @JsonProperty("RegionId")
    private String regionId;
    @JsonProperty("RegionName")
    private String regionName;

    @JsonIgnore
    @JsonProperty("FloorId")
    private String floorId;
    @JsonProperty("FloorName")
    private String floorName;

    @JsonIgnore
    @JsonProperty("CatalogId")
    private String catalogId;
    @JsonProperty("CatalogName")
    private String catalogName;
    @JsonProperty("BusinessHours")
    private String businessHours;
    @JsonProperty("Latitude")
    private String latitude;
    @JsonProperty("Longitude")
    private String longitude;
    @JsonProperty("Detail")
    private String detail;
    @JsonProperty("Discount")
    private List<BJGMDiscount> discount;
    @JsonProperty("Carousel")
    private List<BJGMCarousel> carousel;

    public String getStoreInfoId() {
        return storeInfoId;
    }

    public void setStoreInfoId(String storeInfoId) {
        this.storeInfoId = storeInfoId;
    }

    public String getStoreId() {
        return storeId;
    }

    public void setStoreId(String storeId) {
        this.storeId = storeId;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public String getEnglishName() {
        return englishName;
    }

    public void setEnglishName(String englishName) {
        this.englishName = englishName;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public String getLogoUrl() {
        return logoUrl;
    }

    public void setLogoUrl(String logoUrl) {
        this.logoUrl = logoUrl;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getRegionName() {
        return regionName;
    }

    public void setRegionName(String regionName) {
        this.regionName = regionName;
    }

    public String getFloorId() {
        return floorId;
    }

    public void setFloorId(String floorId) {
        this.floorId = floorId;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public String getCatalogId() {
        return catalogId;
    }

    public void setCatalogId(String catalogId) {
        this.catalogId = catalogId;
    }

    public String getCatalogName() {
        return catalogName;
    }

    public void setCatalogName(String catalogName) {
        this.catalogName = catalogName;
    }

    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public String getLatitude() {
        return latitude;
    }

    public void setLatitude(String latitude) {
        this.latitude = latitude;
    }

    public String getLongitude() {
        return longitude;
    }

    public void setLongitude(String longitude) {
        this.longitude = longitude;
    }

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }

    public List<BJGMDiscount> getDiscount() {
        return discount;
    }

    public void setDiscount(List<BJGMDiscount> discount) {
        this.discount = discount;
    }

    public List<BJGMCarousel> getCarousel() {
        return carousel;
    }

    public void setCarousel(List<BJGMCarousel> carousel) {
        this.carousel = carousel;
    }
}
