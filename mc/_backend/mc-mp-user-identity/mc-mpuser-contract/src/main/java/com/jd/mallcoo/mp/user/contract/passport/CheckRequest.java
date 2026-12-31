package com.jd.mallcoo.mp.user.contract.passport;

import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/21 11:38
 */
@Data
public class CheckRequest {
    /**
     * username
     */
    private String username;

    /**
     * password
     */
    private String password;

    /**
     * persistent
     */
    private Integer persistent;
    /**
     * persistent
     */
    private Integer persistentDays;


    /**
     * 是否执行绑定操作
     */
    private Integer bind;

    /**
     * key
     */
    private String secretKey;

    /**
     * 口令
     */
    @NotNull
    private Long code;
}
