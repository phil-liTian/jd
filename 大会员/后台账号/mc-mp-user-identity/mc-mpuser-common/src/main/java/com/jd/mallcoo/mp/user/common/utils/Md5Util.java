package com.jd.mallcoo.mp.user.common.utils;

import org.springframework.util.DigestUtils;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 16:40
 */
public class Md5Util {

    private static int PASSWORD_LENGTH = 16;

    /**
     * MD5加密
     *
     * @param key 待加密字符串
     * @return
     */
    public static String encodeByMd5(String key) {
        String md5Password = DigestUtils.md5DigestAsHex(key.getBytes());
        return md5Password;
    }

    /**
     * md5加密（8, 16）
     *
     * @param key 需要加密的字符串
     * @return
     */
    public static String md5EncryptTo16(String key) {
        String md5Key = encodeByMd5(key);
        return md5Key.substring(8, 8 + PASSWORD_LENGTH).toUpperCase();
    }
}
