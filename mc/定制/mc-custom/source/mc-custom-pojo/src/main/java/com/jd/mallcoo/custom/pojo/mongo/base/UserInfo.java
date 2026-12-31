package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 用户信息
 */
public class UserInfo {
    //region 用户信息
    /**
     * 姓名
     */
    @Field(value = "UserName")
    private String userName;
    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    //endregion

    public UserInfo(String userName, String avatar, String nickName, String mobile, Long userId) {
        this.userName = userName;
        this.avatar = avatar;
        this.nickName = nickName;
        this.mobile = mobile;
    }

    public UserInfo() {
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
