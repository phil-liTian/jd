package com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/8/21 16:15
 * @desc : 文件描述
 */
public class RegisterCompanyDto {
    @JsonProperty("SalesTaxNo")
    private String salesTaxNo;

    @JsonProperty("SalesTaxName")
    private String salesTaxName;

    @JsonProperty("LegalName")
    private String legalName;

    @JsonProperty("LinkMan")
    private String linkMan;

    @JsonProperty("LinkEmail")
    private String linkEmail;

    @JsonProperty("LinkMobile")
    private String linkMobile;

    @JsonProperty("RegionCode")
    private String regionCode;

    @JsonProperty("CityName")
    private String cityName;

    @JsonProperty("Address")
    private String address;

    @JsonProperty("PhotoBase64")
    private String photoBase64;

    public String getSalesTaxNo() {
        return salesTaxNo;
    }

    public void setSalesTaxNo(String salesTaxNo) {
        this.salesTaxNo = salesTaxNo;
    }

    public String getSalesTaxName() {
        return salesTaxName;
    }

    public void setSalesTaxName(String salesTaxName) {
        this.salesTaxName = salesTaxName;
    }

    public String getLegalName() {
        return legalName;
    }

    public void setLegalName(String legalName) {
        this.legalName = legalName;
    }

    public String getLinkMan() {
        return linkMan;
    }

    public void setLinkMan(String linkMan) {
        this.linkMan = linkMan;
    }

    public String getLinkEmail() {
        return linkEmail;
    }

    public void setLinkEmail(String linkEmail) {
        this.linkEmail = linkEmail;
    }

    public String getLinkMobile() {
        return linkMobile;
    }

    public void setLinkMobile(String linkMobile) {
        this.linkMobile = linkMobile;
    }

    public String getRegionCode() {
        return regionCode;
    }

    public void setRegionCode(String regionCode) {
        this.regionCode = regionCode;
    }

    public String getCityName() {
        return cityName;
    }

    public void setCityName(String cityName) {
        this.cityName = cityName;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getPhotoBase64() {
        return photoBase64;
    }

    public void setPhotoBase64(String photoBase64) {
        this.photoBase64 = photoBase64;
    }
}
