package com.jd.mallcoo.mp.user.contract.passport.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/20 15:05
 */
@Data
public class PostLoginDTO {
    /**
     * firstLogin
     */
    private Integer firstLogin;

    /**
     * forceModifyPwd
     */
    private Integer forceModifyPwd;

    /**
     * mallId
     */
    private Long mallId;

    /**
     * mobile
     */
    private String mobile;

    /**
     * checkPhoneForLogin
     */
    private Integer checkPhoneForLogin;

    /**
     * checkAuthCode
     */
    private Integer checkAuthCode;

    /**
     * persistent
     */
    private Integer persistent;

    /**
     * persistentDays
     */
    private Integer persistentDays;

    /**
     * password
     */
    private String password;

    /**
     * userName
     */
    private String userName;

    /**
     * ticket
     */
    private String ticket;

    /**
     * ticket
     */
    private String googleSecretKey;
    /**
     * 是否异常IP（与上次登录IP不通）
     */
    private Boolean noSafeIP;
    /**
     * 是否弱口令
     */
    private Boolean weakPwd;

}
