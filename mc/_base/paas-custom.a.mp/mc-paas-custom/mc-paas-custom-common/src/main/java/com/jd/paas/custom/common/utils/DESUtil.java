package com.jd.paas.custom.common.utils;

import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.spec.SecretKeySpec;
import java.util.Base64;

/**
 * @Author penghaiqing3
 * @Date 2025/11/7 10:42
 * @Desc DES加解密工具类
 */
public class DESUtil {
    private static final String ALGORITHM = "DES";
    private static final String TRANSFORMATION = "DES/ECB/PKCS5Padding";

    // 固定的DES密钥 (Base64编码)
    private static final String FIXED_KEY = "wER+fPX9WVE=";

    /**
     * 使用指定密钥字符串生成SecretKey对象
     * @param keyString Base64编码的密钥字符串
     * @return SecretKey对象
     */
    private static SecretKey getSecretKey(String keyString) {
        byte[] keyBytes = Base64.getDecoder().decode(keyString);
        return new SecretKeySpec(keyBytes, ALGORITHM);
    }

    /**
     * DES加密
     * @param plainText 明文
     * @param keyString Base64编码的密钥字符串
     * @return Base64编码的密文
     * @throws Exception 加密异常
     */
    public static String encrypt(String plainText, String keyString) {
        try {
            // 创建密码器
            Cipher cipher = Cipher.getInstance(TRANSFORMATION);
            // 初始化为加密模式
            SecretKey secretKey = getSecretKey(keyString);
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);
            // 执行加密
            byte[] encryptedBytes = cipher.doFinal(plainText.getBytes("UTF-8"));
            // 返回Base64编码的结果
            return Base64.getEncoder().encodeToString(encryptedBytes);
        } catch (Exception e) {
            return "";
        }
    }

    /**
     * DES解密
     * @param cipherText Base64编码的密文
     * @param keyString Base64编码的密钥字符串
     * @return 解密后的明文
     * @throws Exception 解密异常
     */
    public static String decrypt(String cipherText, String keyString){
        try {
            // 创建密码器
            Cipher cipher = Cipher.getInstance(TRANSFORMATION);
            // 初始化为解密模式
            SecretKey secretKey = getSecretKey(keyString);
            cipher.init(Cipher.DECRYPT_MODE, secretKey);
            // 解码Base64密文
            byte[] encryptedBytes = Base64.getDecoder().decode(cipherText);
            // 执行解密
            byte[] decryptedBytes = cipher.doFinal(encryptedBytes);
            // 返回解密后的字符串
            return new String(decryptedBytes, "UTF-8");
        } catch (Exception e) {
            return "";
        }
    }
}
