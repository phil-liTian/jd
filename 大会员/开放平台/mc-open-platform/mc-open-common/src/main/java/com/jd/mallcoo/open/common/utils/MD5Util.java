package com.jd.mallcoo.open.common.utils;

import java.security.MessageDigest;

/**
 * MD5加密
 */
public class MD5Util {

    /**
     * 将source进行md加密，结果是128位二进制数。
     * 将结果进行采用十六进制转换输出字符串
     */
    public static String getMD5(String signStr) throws Exception {

        MessageDigest md5Instance = null;
        md5Instance = MessageDigest.getInstance("MD5");
        md5Instance.update(signStr.getBytes("utf-8"));
        var source = md5Instance.digest();

        char hexDigits[] = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};
        int j = source.length;
        char str[] = new char[j * 2];
        int k = 0;
        for (byte byte0 : source) {
            str[k++] = hexDigits[byte0 >>> 4 & 0xf];
            str[k++] = hexDigits[byte0 & 0xf];
        }

        return new String(str).substring(8, 24);
    }

}
