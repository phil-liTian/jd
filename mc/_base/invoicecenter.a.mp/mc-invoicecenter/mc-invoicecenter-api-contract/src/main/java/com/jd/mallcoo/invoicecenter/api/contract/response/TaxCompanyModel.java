package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 17:47
 * @desc : 文件描述
 */
public class TaxCompanyModel {
    @JsonProperty("KeyNo")
    private String keyNo;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("CreditCode")
    private String creditCode;

    @JsonProperty("Address")
    private String address;

    @JsonProperty("ContactNumber")
    private String contactNumber;

    public String getKeyNo() {
        return keyNo;
    }

    public void setKeyNo(String keyNo) {
        this.keyNo = keyNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCreditCode() {
        return creditCode;
    }

    public void setCreditCode(String creditCode) {
        this.creditCode = creditCode;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getContactNumber() {
        return contactNumber;
    }

    public void setContactNumber(String contactNumber) {
        this.contactNumber = contactNumber;
    }
}
