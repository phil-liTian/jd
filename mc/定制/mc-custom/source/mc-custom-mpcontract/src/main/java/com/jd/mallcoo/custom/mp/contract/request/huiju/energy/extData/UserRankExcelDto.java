package com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * 绿能排行榜表
 */
public class UserRankExcelDto {

    @ExcelProperty(order =0,value = "activityid")
    private String activityID;

    @ExcelProperty(order =1,value = "openid")
    private String openID;

    @ExcelProperty(order =2,value = "分数")
    private String totalValue;

    /**
     * 剩余能量值
     */
    @ExcelProperty(order =3,value = "可用分数")
    private String remainingValue;

    /**
     * 已使用能量值
     */
    @ExcelProperty(order =4,value = "已使用分数")
    private String usingValue;

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getTotalValue() {
        return totalValue;
    }

    public void setTotalValue(String totalValue) {
        this.totalValue = totalValue;
    }

    public String getRemainingValue() {
        return remainingValue;
    }

    public void setRemainingValue(String remainingValue) {
        this.remainingValue = remainingValue;
    }

    public String getUsingValue() {
        return usingValue;
    }

    public void setUsingValue(String usingValue) {
        this.usingValue = usingValue;
    }
}
