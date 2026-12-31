package com.jd.mallcoo.mp.user.common;

/**
 * 常用正则表达式
 *
 * @author damon
 * @date 2020-08-17
 */
public class RegexConstant {
    /**
     * 手机号码正则表达式
     */
    public static final String CELLPHONE = "^(13|14|15|16|17|18|19)\\d{9}$";

    /**
     * 身份证号码正则表达式
     */
    public static final String ID_CARD_NO = "^[1-9]\\d{5}[1-9]\\d{3}((0\\d)|(1[0-2]))(([0|1|2]\\d)|3[0-1])\\d{3}([0-9]|X|x)$";
}


