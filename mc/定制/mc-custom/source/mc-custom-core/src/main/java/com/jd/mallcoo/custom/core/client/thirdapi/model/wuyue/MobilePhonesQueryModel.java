package com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue;

/**
 * @author : penghaiqing3
 * @date : 2023/1/10 17:24
 * @desc : 文件描述
 */
public class MobilePhonesQueryModel {
    private String mobilePhone;
    /**
     * -1：不存在， 0：正式员⼯， 1：合作⽅， 2：供应商
     */
    private int employeeType;

    public String getMobilePhone() {
        return mobilePhone;
    }

    public void setMobilePhone(String mobilePhone) {
        this.mobilePhone = mobilePhone;
    }

    public int getEmployeeType() {
        return employeeType;
    }

    public void setEmployeeType(int employeeType) {
        this.employeeType = employeeType;
    }
}
