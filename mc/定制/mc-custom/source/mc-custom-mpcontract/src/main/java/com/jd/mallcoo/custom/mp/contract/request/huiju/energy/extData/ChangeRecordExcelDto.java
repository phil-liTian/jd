package com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * 变更记录
 */
public class ChangeRecordExcelDto {

    @ExcelProperty(order =0,value = "openid")
    private String openID;

    @ExcelProperty(order =1,value = "phone")
    private String phone;
    /**
     * 类型描述
     */
    @ExcelProperty(order =2,value = "title")
    private String sourceTitle;


    @ExcelProperty(order =3,value = "id")
    private String refID;

    @ExcelProperty(order =4,value = "iscollect")
    private String isCollect;

    @ExcelProperty(order =5,value = "collecttime")
    private String collectTime;

    @ExcelProperty(order =6,value = "energy")
    private String energyValue;

    @ExcelProperty(order =7,value = "source")
    private String sourceType;

    @ExcelProperty(order =8,value = "remark")
    private String remark;

    /**
     * 项目ID
     */
    @ExcelProperty(order =9,value = "mallid")
    private String mallID;

    /**
     * 项目ID
     */
    @ExcelProperty(order =10,value = "actid")
    private String activityID;

    /**
     * ShopID
     */
    @ExcelProperty(order =11,value = "shopid")
    private String shopID;

    /**
     * ShopName
     */
    @ExcelProperty(order =12,value = "shopname")
    private String shopName;

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getSourceTitle() {
        return sourceTitle;
    }

    public void setSourceTitle(String sourceTitle) {
        this.sourceTitle = sourceTitle;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getIsCollect() {
        return isCollect;
    }

    public void setIsCollect(String isCollect) {
        this.isCollect = isCollect;
    }

    public String getCollectTime() {
        return collectTime;
    }

    public void setCollectTime(String collectTime) {
        this.collectTime = collectTime;
    }

    public String getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(String energyValue) {
        this.energyValue = energyValue;
    }

    public String getSourceType() {
        return sourceType;
    }

    public void setSourceType(String sourceType) {
        this.sourceType = sourceType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getMallID() {
        return mallID;
    }

    public void setMallID(String mallID) {
        this.mallID = mallID;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getShopID() {
        return shopID;
    }

    public void setShopID(String shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}
