package com.jd.mallcoo.custom.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-09-21
 */
public class GetUserInfoByPlateNoResponse {
    /**
     * 用户id
     * >0表示绑定了会员
     */
    @JsonProperty("UID")
    private long userId;
    /**
     * 用户名
     */
    @JsonProperty("UserName")
    private String userName;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     *手机号
     */
    @JsonProperty("Phone")
    private String phone;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }
}
