package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class TelPhone {
    /**
     * 号码说明
     */
    @ApiModelProperty(value = "号码说明")
    private String phoneRemark;

    /**
     * 固定电话号码
     */
    @ApiModelProperty(value = "固定电话号码")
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
