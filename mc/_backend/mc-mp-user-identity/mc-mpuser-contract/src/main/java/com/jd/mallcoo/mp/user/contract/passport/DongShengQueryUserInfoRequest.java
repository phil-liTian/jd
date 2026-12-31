package com.jd.mallcoo.mp.user.contract.passport;

public class DongShengQueryUserInfoRequest {

    private String phone;

    private String timestamp;

    private String sign;


    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(String timestamp) {
        this.timestamp = timestamp;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public DongShengQueryUserInfoRequest() {
        timestamp = String.valueOf(System.currentTimeMillis());
    }
}
