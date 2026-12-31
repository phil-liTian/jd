package com.jd.mallcoo.mp.task.core.util;

import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * 加密帮助类
 */
public class EncryptHelper {

    /**
     * MD5 加密 (32位)
     *
     * @param str 待加密字符串
     * @return MD5 加密结果
     */
    public static String md5Encrypt(String str) {
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] digest = md.digest(str.getBytes());
            StringBuilder sb = new StringBuilder();
            for (byte b : digest) {
                sb.append(String.format("%02x", b));
            }
            return sb.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("MD5 encryption failed", e);
        }
    }
}
