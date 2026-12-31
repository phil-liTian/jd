package com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class CertificateRecordExcelDto {

    @ExcelProperty(order =0,value = "id")
    private String refID;

    @ExcelProperty(order =1,value = "openid")
    private String openID;

    @ExcelProperty(order =2,value = "activityid")
    private String activityID;

    @ExcelProperty(order =3,value = "type")
    private String type;

    @ExcelProperty(order =4,value = "co2")
    private String value;

    @ExcelProperty(order =5,value = "copertime")
    private String time;

    @ExcelProperty(order =6,value = "title")
    private String title;

    @ExcelProperty(order =8,value = "certificateno")
    private String certificateNo;

    @ExcelProperty(order =9,value = "消耗")
    private String energyValue;

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getTime() {
        return time;
    }

    public void setTime(String time) {
        this.time = time;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getCertificateNo() {
        return certificateNo;
    }

    public void setCertificateNo(String certificateNo) {
        this.certificateNo = certificateNo;
    }

    public String getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(String energyValue) {
        this.energyValue = energyValue;
    }
}
