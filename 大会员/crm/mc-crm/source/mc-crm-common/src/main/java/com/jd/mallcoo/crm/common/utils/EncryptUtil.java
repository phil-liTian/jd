package com.jd.mallcoo.crm.common.utils;

import org.apache.commons.codec.digest.DigestUtils;
import org.apache.commons.lang3.StringUtils;

public class EncryptUtil {

    public static String md5EncryptTo16(String str) {
        String encryptStr = DigestUtils.md5Hex(str);
        if (StringUtils.isBlank(encryptStr) || encryptStr.length() < 30) {
            return "";
        } else {
            return encryptStr.substring(8, 24);
        }
    }
}
