package com.jd.mallcoo.custom.mp.contract.request.huaxi;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.UploadDataBase;

/**
 * @author liuxiaoqing45
 * @date 2024-05-28
 */
public class UpdateOwnerRequest extends UploadDataBase {

    @JsonProperty("MallID")
    @ExcelIgnore
    private long mallId;
    /**
     * 手机号
     */
    @ExcelProperty(index = 0)
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @ExcelProperty(index = 1)
    private String userName;
    /**
     * 地址
     */
    @JsonProperty("Address")
    @ExcelProperty(index = 2)
    private String address;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
