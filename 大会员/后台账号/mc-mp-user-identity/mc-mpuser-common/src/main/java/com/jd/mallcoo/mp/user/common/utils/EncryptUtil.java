package com.jd.mallcoo.mp.user.common.utils;

import org.apache.commons.codec.digest.DigestUtils;
import org.springframework.util.StringUtils;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/10/22 11:49
 */
public class EncryptUtil {
    public static String md5EncryptTo16(String str) {
        String encryptStr = DigestUtils.md5Hex(str);
        if (StringUtils.isEmpty(encryptStr) || encryptStr.length() < 30) {
            return "";
        } else {
            return encryptStr.substring(8, 24);
        }
    }
}
