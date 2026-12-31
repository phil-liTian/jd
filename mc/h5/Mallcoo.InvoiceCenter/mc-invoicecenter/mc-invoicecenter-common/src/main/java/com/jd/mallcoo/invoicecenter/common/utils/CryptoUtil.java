package com.jd.mallcoo.invoicecenter.common.utils;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Base64;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:27
 * @desc : 文件描述
 */
public class CryptoUtil {

    public static String strToBase64(String content) {
        return Base64.getEncoder()
                .encodeToString(content.getBytes(StandardCharsets.UTF_8));
    }

    public static String Base64toStr(String content) {
        var codes = Base64.getDecoder().decode(content);
        return new String(codes);
    }


    /**
     * md5 返回的是小写
     * @param content
     * @return
     */
    public static String strToMd5(String content) {
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] hashBytes = md.digest(content.getBytes());

            StringBuilder sb = new StringBuilder();
            for (byte b : hashBytes) {
                sb.append(String.format("%02x", b));
            }

            return sb.toString();
        } catch (NoSuchAlgorithmException e) {

        }
        return "";
    }

    public static String aesEncrypt(String str, String key) {
        try {
            byte[] toEncryptArray = str.getBytes(StandardCharsets.UTF_8);

            SecretKeySpec secretKey = new SecretKeySpec(key.getBytes(StandardCharsets.UTF_8), "AES");
            Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);
            byte[] resultArray = cipher.doFinal(toEncryptArray);
            return Base64.getEncoder().encodeToString(resultArray);
        } catch (Exception e) {
            e.printStackTrace();
        }
        return null;
    }
}
