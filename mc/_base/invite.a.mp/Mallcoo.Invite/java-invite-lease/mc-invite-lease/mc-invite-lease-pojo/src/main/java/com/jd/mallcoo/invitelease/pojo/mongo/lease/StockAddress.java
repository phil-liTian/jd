package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 库存地址
 * @author mallcoo
 */
public class StockAddress {

    @Field("AddressId")
    private String addressId = java.util.UUID.randomUUID().toString().replace("-", "");

    @Field("Address")
    private String address;

    @Field("Count")
    private int count;

    @Field("IsDefault")
    private int isDefault;

    // Getters and Setters

    public String getAddressId() {
        return addressId;
    }

    public void setAddressId(String addressId) {
        this.addressId = addressId;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public int getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(int isDefault) {
        this.isDefault = isDefault;
    }
}
