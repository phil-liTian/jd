package com.jd.mallcoo.custom.core.client.advertise.dto;

/**
 * @Description 广告请求DTO
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:49
 **/
public class AdvertiseRequest {

    /**
     * 媒体账号
     */
    private String userName;

    /**
     * 媒体密码
     */
    private String password;

    /**
     * 查询日期
     */
    private String date;

    /**
     * 广告位ID
     */
    private String advertId;

    /**
     * 签名
     */
    private String sign;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public String getAdvertId() {
        return advertId;
    }

    public void setAdvertId(String advertId) {
        this.advertId = advertId;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    @Override
    public String toString() {
        return "AdvertiseRequestDTO{" +
                "userName='" + userName + '\'' +
                ", password='" + password + '\'' +
                ", date='" + date + '\'' +
                ", advertId='" + advertId + '\'' +
                ", sign='" + sign + '\'' +
                '}';
    }
}