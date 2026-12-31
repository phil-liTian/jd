package com.jd.mallcoo.crm.message.mq;

import com.jd.mallcoo.crm.message.model.UserInfoInnerMsg;

/**
 * 用户资料更新 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserInfoUpdateMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户资料
     */
    private UserInfoInnerMsg userInfo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public UserInfoInnerMsg getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(UserInfoInnerMsg userInfo) {
        this.userInfo = userInfo;
    }
}
