package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 领取 地址
 */
public class ReceiveAddressModel implements Serializable {
    public ReceiveAddressModel() {
    }

    /**
     * 领取地址ID
     */
    @Field(value = "AddressID")
    private String AddressID;

    /**
     * 地址名称
     */
    @Field(value = "Address")
    private String address;

    /**
     *  数量
     */
    @Field(value = "Count")
    private Integer count;

    public String getAddressID() {
        return AddressID;
    }

    public void setAddressID(String addressID) {
        AddressID = addressID;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}
