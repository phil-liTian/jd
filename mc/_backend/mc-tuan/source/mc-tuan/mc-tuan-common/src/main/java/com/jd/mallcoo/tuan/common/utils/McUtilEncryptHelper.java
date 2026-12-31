package com.jd.mallcoo.tuan.common.utils;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;

public class McUtilEncryptHelper {

    /**
     * MD5加密（16位）
     * @param encryptString 需要加密的字符串
     */
    public static String md5EncryptTo32(String encryptString) {
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] bytes = encryptString.getBytes(StandardCharsets.UTF_8);
            byte[] array = md.digest(bytes);
            StringBuilder stringBuilder = new StringBuilder();
            for (byte b : array) {
                stringBuilder.append(Integer.toHexString((b & 0xFF) | 0x100), 1, 3);
            }
            return stringBuilder.toString();
        } catch (Exception e) {
            return "";
        }
    }

}
