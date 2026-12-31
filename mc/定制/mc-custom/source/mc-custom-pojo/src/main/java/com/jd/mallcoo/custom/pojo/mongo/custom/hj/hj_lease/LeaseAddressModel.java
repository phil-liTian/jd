package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import org.springframework.data.mongodb.core.mapping.Field;

public class LeaseAddressModel {

    /**
     * 领取地址
     */
    @Field(value = "Address")
    private String address;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;
    @Field(value = "SysID")
    private String sysID;

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }


}
