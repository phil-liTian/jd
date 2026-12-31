package com.jd.mallcoo.crm.openapi.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.pojo.json.TelPhone;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-11-30
 */
public class UpdateShopRequest {
    /**
     * 主键
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 补充名称
     */
    @JsonProperty("SecondaryName")
    private String secondaryName;

    /**
     * 拼音
     */
    @JsonProperty("PinYin")
    private String pinyin;

    /**
     * 商户类型
     */
    @JsonProperty("ShopType")
    private Integer shopType;

    /**
     * 业态ID 一级
     */
    @JsonProperty("CommercialID")
    private Long commercialTypeId;

    /**
     * 业态ID 二级
     */
    @JsonProperty("SubCommercialID")
    private Long subCommercialTypeId;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    private String bizDesc;

    /**
     * 地址
     */
    @JsonProperty("Address")
    private String address;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @JsonProperty("Status")
    private Integer bizStatus;

    /**
     * 商户电话列表
     */
    @JsonProperty("TelphoneList")
    private List<TelPhone> telPhoneList;

    /**
     * 快速查询号
     */
    @JsonProperty("SearchNum")
    private String searchNum;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public String getPinyin() {
        return pinyin;
    }

    public void setPinyin(String pinyin) {
        this.pinyin = pinyin;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Long getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Long commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public Long getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Long subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public List<TelPhone> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }
}
