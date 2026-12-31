package com.jd.mallcoo.mp.user.contract.passport.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/17 19:09
 */
@Data
public class LoginDTO {

    /**
     * 商场ID
     */
    private String mallId;

    /**
     * 手机
     */
    private String mobile;
}
