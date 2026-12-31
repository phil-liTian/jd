package com.jd.mallcoo.open.api.web.model.user.v2.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.Date;

/**
 * [获取用户信息接口]返回结果
 *
 * @author converted from C#
 */
@Data
public class GetUserByTokenModel {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 头像地址
     */
    @JsonProperty("Avatar")
    private String avatar;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;

    /**
     * 微信OpenID
     */
    @JsonProperty("WXOpenID")
    private String wxOpenID;

    /**
     * 过期时间(单位:分钟)
     */
    @JsonProperty("Expires")
    private Long expires;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 性别 1|男,2|女,0|不明的
     */
    @JsonProperty("Gender")
    private Integer gender;

    /**
     * 年龄
     */
    @JsonProperty("Age")
    private Integer age;

    /**
     * 生日
     */
    @JsonProperty("Birthday")
    private String birthday;

    /**
     * 用户注册时间
     */
    @JsonProperty("UserCreateTime")
    private Date userCreateTime;
}
