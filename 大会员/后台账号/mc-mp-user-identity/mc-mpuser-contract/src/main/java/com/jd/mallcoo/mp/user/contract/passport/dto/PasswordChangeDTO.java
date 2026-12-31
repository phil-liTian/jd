package com.jd.mallcoo.mp.user.contract.passport.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 19:00
 */
@Data
public class PasswordChangeDTO {

    /**
     * isPersistent
     */
    private Integer persistent;

    /**
     * 是否第一次
     */
    private Integer first;

    /**
     * 是否强制修改密码
     */
    private Integer forceModifyPwd;

    /**
     * 密码
     */
    private String pwd;

    /**
     * titleMsg
     */
    private String titleMsg;

    /**
     * callbackUrl
     */
    private String callbackUrl;

    /**
     * userName
     */
    private String userName;

}
