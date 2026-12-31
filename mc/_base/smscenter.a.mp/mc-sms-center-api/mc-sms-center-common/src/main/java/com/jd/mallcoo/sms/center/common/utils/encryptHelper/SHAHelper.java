package com.jd.mallcoo.sms.center.common.utils.encryptHelper;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * SHA加密
 */
public class SHAHelper {
    /**
     * SHA-1加密
     * @param content
     * @return
     */
    public static  String SHAEncrypt(String content){
        try {
            MessageDigest digest = MessageDigest.getInstance("SHA-1");
            byte[] buffer = digest.digest(content.getBytes(StandardCharsets.UTF_8));

            StringBuilder stringBuilder = new StringBuilder();
            for (byte b : buffer) {
                stringBuilder.append(String.format("%02X", b));
            }

            return stringBuilder.toString();
        } catch (NoSuchAlgorithmException e) {
            e.printStackTrace();
            return null;
        }
    }
    /**
     * SHA-256
     * @param content
     * @return
     */
    public static  String SHA256Encrypt(String content){
        try {
            MessageDigest digest = MessageDigest.getInstance("SHA-256");
            byte[] hash = digest.digest(content.getBytes(StandardCharsets.UTF_8));

            StringBuilder builder = new StringBuilder();
            for (byte b : hash) {
                String hex = String.format("%02X", b);
                builder.append(hex);
            }

            return builder.toString();
        } catch (NoSuchAlgorithmException e) {
            e.printStackTrace();
        }

        return null;
    }

    /**
     * HmacSHA256
     * @param secret
     * @param signKey
     * @return
     */
    public static String HMACSHA256HEX(String secret, String signKey) {
        secret = secret != null ? secret : "";
        byte[] keyByte = secret.getBytes(StandardCharsets.UTF_8);
        byte[] messageBytes = signKey.getBytes(StandardCharsets.UTF_8);
        try {
            Mac hmacSha256 = Mac.getInstance("HmacSHA256");
            SecretKeySpec keySpec = new SecretKeySpec(keyByte, "HmacSHA256");
            hmacSha256.init(keySpec);
            byte[] hashMessage = hmacSha256.doFinal(messageBytes);
            StringBuilder builder = new StringBuilder();
            for (byte b : hashMessage) {
                builder.append(String.format("%02x", b));
            }
            return builder.toString();
        } catch (NoSuchAlgorithmException | InvalidKeyException e) {
            e.printStackTrace();
        }
        return "";
    }

    /**
     * 加密HmacSHA256
     * @param key
     * @param data
     * @return
     */
    public static byte[] HMacSha256(byte[] key, String data) {
        try {
            Mac hmacSha256 = Mac.getInstance("HmacSHA256");
            SecretKeySpec secretKey = new SecretKeySpec(key, "HmacSHA256");
            hmacSha256.init(secretKey);
            return hmacSha256.doFinal(data.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException | InvalidKeyException e) {
            e.printStackTrace();
        }
        return null;
    }

    public static  String HMACSHA1Encrypt(String input, String key, Charset charset) throws NoSuchAlgorithmException, InvalidKeyException {
        Mac hmacSha1 = Mac.getInstance("HmacSHA1");
        SecretKeySpec secretKey = new SecretKeySpec(key.getBytes(charset), "HmacSHA1");
        hmacSha1.init(secretKey);
        byte[] hashBytes = hmacSha1.doFinal(input.getBytes(charset));
        return  BytesHelper.bytesToHex(hashBytes);
    }
}
