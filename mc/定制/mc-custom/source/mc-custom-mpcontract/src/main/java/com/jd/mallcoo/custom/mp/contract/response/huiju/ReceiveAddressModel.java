package com.jd.mallcoo.custom.mp.contract.response.huiju;

import io.swagger.annotations.ApiModelProperty;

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
    @ApiModelProperty(value = "领取地址ID")
    private String AddressID;

    /**
     * 地址名称
     */
    @ApiModelProperty(value = "地址名称")
    private String address;

    /**
     *  数量
     */
    @ApiModelProperty(value = "数量")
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
