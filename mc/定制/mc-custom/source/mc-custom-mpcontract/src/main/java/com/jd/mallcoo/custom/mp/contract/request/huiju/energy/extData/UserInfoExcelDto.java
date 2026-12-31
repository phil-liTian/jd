package com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * 绿能用户信息表
 */
public class UserInfoExcelDto {

    @ExcelProperty(order =0,value = "openid")
    private String openID;

    @ExcelProperty(order =1,value = "firsttime")
    private String firstTime;

    @ExcelProperty(order =2,value = "phone")
    private String phone;

    @ExcelProperty(order =3,value = "mallid")
    private String mallId;

    @ExcelProperty(order =4,value = "actid")
    private String activityID;

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getFirstTime() {
        return firstTime;
    }

    public void setFirstTime(String firstTime) {
        this.firstTime = firstTime;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getMallId() {
        return mallId;
    }

    public void setMallId(String mallId) {
        this.mallId = mallId;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }
}
