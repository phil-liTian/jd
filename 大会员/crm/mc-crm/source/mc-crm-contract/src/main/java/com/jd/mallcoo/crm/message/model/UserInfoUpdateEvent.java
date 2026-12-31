package com.jd.mallcoo.crm.message.model;

/**
 * 用户资料更新事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserInfoUpdateEvent extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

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
