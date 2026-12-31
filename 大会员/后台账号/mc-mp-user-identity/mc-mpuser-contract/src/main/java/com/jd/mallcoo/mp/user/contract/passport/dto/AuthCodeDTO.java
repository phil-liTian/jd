package com.jd.mallcoo.mp.user.contract.passport.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/20 18:11
 */
@Data
public class AuthCodeDTO {

    /**
     * qrCodeUrl
     */
    private String qrCodeUrl;

    /**
     * IsBind
     */
    private Integer bind;

    /**
     * userName
     */
    private String userName;
    /**
     * issuer
     */
    private String issuer;
    /**
     * userSecretKey
     */
    private String secretKey;
}
