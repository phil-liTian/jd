package com.jd.mallcoo.custom.contract.base;

import io.swagger.annotations.ApiModelProperty;

public class TelPhone {
    //@ApiModelProperty("号码说明")
    private String phoneRemark;
    //@ApiModelProperty("固定电话号码")
    private String phone;

    public String getPhoneRemark() {
        return phoneRemark;
    }

    public void setPhoneRemark(String phoneRemark) {
        this.phoneRemark = phoneRemark;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }
}
