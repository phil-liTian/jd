package com.jd.mallcoo.open.api.web.util;

import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.DESedeKeySpec;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

/**
 * 加解密工具类
 */
@Slf4j
@Component
public class EncryptHelper {

    @Value("${encrypt.des3.key:mallcoo_open_platform_key_24}")
    private String des3Key;

    private static String DES3_KEY;

    @PostConstruct
    public void init() {
        DES3_KEY = des3Key;
    }

    /**
     * DES3加密
     *
     * @param plainText 明文
     * @return 加密后的Base64字符串
     */
    public static String des3Encrypt(String plainText) {
        if (plainText == null || plainText.isEmpty()) {
            return plainText;
        }
        try {
            // 确保密钥长度为24字节
            byte[] keyBytes = ensureKeyLength(DES3_KEY);
            DESedeKeySpec spec = new DESedeKeySpec(keyBytes);
            SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DESede");
            SecretKey secretKey = keyFactory.generateSecret(spec);

            Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);

            byte[] encryptedBytes = cipher.doFinal(plainText.getBytes(StandardCharsets.UTF_8));
            return Base64.getEncoder().encodeToString(encryptedBytes);
        } catch (Exception e) {
            log.error("DES3加密失败: {}", e.getMessage());
            return plainText;
        }
    }

    /**
     * DES3解密
     *
     * @param encryptedText 加密的Base64字符串
     * @return 解密后的明文
     */
    public static String des3Decrypt(String encryptedText) {
        if (encryptedText == null || encryptedText.isEmpty()) {
            return encryptedText;
        }
        try {
            // 确保密钥长度为24字节
            byte[] keyBytes = ensureKeyLength(DES3_KEY);
            DESedeKeySpec spec = new DESedeKeySpec(keyBytes);
            SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DESede");
            SecretKey secretKey = keyFactory.generateSecret(spec);

            Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
            cipher.init(Cipher.DECRYPT_MODE, secretKey);

            byte[] decryptedBytes = cipher.doFinal(Base64.getDecoder().decode(encryptedText));
            return new String(decryptedBytes, StandardCharsets.UTF_8);
        } catch (Exception e) {
            log.error("DES3解密失败: {}", e.getMessage());
            return encryptedText;
        }
    }

    /**
     * 确保密钥长度为24字节
     */
    private static byte[] ensureKeyLength(String key) {
        byte[] keyBytes = key.getBytes(StandardCharsets.UTF_8);
        byte[] result = new byte[24];
        if (keyBytes.length >= 24) {
            System.arraycopy(keyBytes, 0, result, 0, 24);
        } else {
            System.arraycopy(keyBytes, 0, result, 0, keyBytes.length);
            // 填充剩余字节
            for (int i = keyBytes.length; i < 24; i++) {
                result[i] = keyBytes[i % keyBytes.length];
            }
        }
        return result;
    }
}
