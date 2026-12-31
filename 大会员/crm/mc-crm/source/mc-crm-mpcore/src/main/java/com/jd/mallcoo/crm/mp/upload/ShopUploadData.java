package com.jd.mallcoo.crm.mp.upload;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.baomidou.mybatisplus.annotation.TableField;
import com.jd.mallcoo.crm.mp.export.converters.ShopTypeConverter;
import com.jd.mallcoo.crm.pojo.json.TelPhone;
import com.jd.mallcoo.crm.pojo.typehandles.TelphoneTypeHandler;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-02
 */
public class ShopUploadData extends UploadDataBase {
    /**
     * 商户类型
     */
    @ExcelProperty(index = 0, converter = ShopTypeConverter.class)
    private Integer shopType;

    /**
     * 名称
     */
    @NotBlank
    @Length(max = 25)
    @ExcelProperty(index = 1)
    private String name;

    /**
     * 补充名称
     */
    @Length(max = 25)
    @ExcelProperty(index = 2)
    private String secondaryName;

    /**
     * 业态名称 一级
     */
    @NotBlank
    @Length(max = 8)
    @ExcelProperty(index = 3)
    private String commercialTypeName;

    /**
     * 业态名称 二级
     */
    @NotBlank
    @Length(max = 8)
    @ExcelProperty(index = 4)
    private String subCommercialTypeName;

    /**
     * 简介
     */
    @Length(max = 150)
    @ExcelProperty(index = 5)
    private String bizDesc;

    /**
     * 地址
     */
    @Length(max = 50)
    @ExcelProperty(index = 6)
    private String address;

    /**
     * 快速查询号
     */
    @Length(max = 50)
    @ExcelProperty(index = 7)
    private String searchNum;

    /**
     * 第三方商户ID
     */
    @Length(max = 100)
    @ExcelProperty(index = 8)
    private String thirdShopId;

    /**
     * 商户电话列表
     */
    @ExcelProperty(index = 9)
    private String telPhoneString;

    /**
     * 业态ID 一级
     */
    @ExcelIgnore
    private Integer commercialTypeId;

    /**
     * 业态ID 二级
     */
    @ExcelIgnore
    private Integer subCommercialTypeId;

    /**
     * 商户电话列表
     */
    @ExcelIgnore
    private List<TelPhone> telPhoneList;

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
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

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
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

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }

    public String getThirdShopId() {
        return thirdShopId;
    }

    public void setThirdShopId(String thirdShopId) {
        this.thirdShopId = thirdShopId;
    }

    public String getTelPhoneString() {
        return telPhoneString;
    }

    public void setTelPhoneString(String telPhoneString) {
        this.telPhoneString = telPhoneString;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public List<TelPhone> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }
}
