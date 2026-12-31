package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class UserInfoVO {
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }
}
