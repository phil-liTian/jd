package com.jd.mallcoo.custom.common.utils;

import org.bouncycastle.jce.provider.BouncyCastleProvider;

import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.security.*;
import java.util.Arrays;
import java.util.Base64;

/**
 * @author : penghaiqing3
 * @date : 2024/3/29 11:43
 * @desc : 文件描述
 */
public class AESUtil {
    // AES密钥算法
    private static final String KEY_ALGORITHM = "AES";

    // 密钥补位到16字节
    private static byte[] keyTo16Bytes(String key) {
        if (key.length() != 8) {
            throw new IllegalArgumentException("Key length must be 8 characters.");
        }
        return Arrays.copyOf(key.getBytes(), 16); // 补位至16字节
    }

    // AES加密
    public static String encrypt(String data, String key) {
        try {
            Key k = generateKey(keyTo16Bytes(key));
            Cipher cipher = Cipher.getInstance(KEY_ALGORITHM);
            cipher.init(Cipher.ENCRYPT_MODE, k);
            byte[] encryptedData = cipher.doFinal(data.getBytes());
            return Base64.getEncoder().encodeToString(encryptedData); // 使用Base64编码
        } catch (Exception e) {
            return "";
        }
    }

    // AES解密
    public static String decrypt(String data, String key) {
        try {
            Key k = generateKey(keyTo16Bytes(key));
            Cipher cipher = Cipher.getInstance(KEY_ALGORITHM);
            cipher.init(Cipher.DECRYPT_MODE, k);
            byte[] decryptedData = cipher.doFinal(Base64.getDecoder().decode(data)); // 使用Base64解码
            return new String(decryptedData);
        } catch (Exception e) {
            return "";
        }
    }

    // 转换密钥
    private static Key generateKey(byte[] key) {
        return new SecretKeySpec(key, KEY_ALGORITHM);
    }

    static {
        Security.addProvider(new BouncyCastleProvider());
    }

    /**
     * AES加密:CBC加密方式，Pkcs7填充方式
     *
     * @param plaintext
     * @param key
     * @param iv
     * @return
     * @throws Exception
     */
    public static String encrypt(String plaintext, String key, String iv) {
        try {
            // 将密钥和IV转换为字节数组
            byte[] keyBytes = key.getBytes("UTF-8");
            byte[] ivBytes = iv.getBytes("UTF-8");

            // 生成密钥
            SecretKey secretKey = new SecretKeySpec(keyBytes, "AES");
            IvParameterSpec ivSpec = new IvParameterSpec(ivBytes);

            // 初始化加密器
            Cipher cipher = Cipher.getInstance("AES/CBC/PKCS7Padding", "BC");
            cipher.init(Cipher.ENCRYPT_MODE, secretKey, ivSpec);

            // 加密
            byte[] ciphertextBytes = cipher.doFinal(plaintext.getBytes("UTF-8"));

            // 将密文字节数组转换为Base64编码的字符串
            return Base64.getEncoder().encodeToString(ciphertextBytes);
        } catch (Exception ex) {
            throw new RuntimeException(ex);
        }

    }

    public static String decrypt(String ciphertext, String key, String iv) {
        try {
            // 将密钥和IV转换为字节数组
            byte[] keyBytes = key.getBytes("UTF-8");

            byte[] ivBytes = iv.getBytes("UTF-8");

            // 将Base64编码的密文转换为字节数组
            byte[] ciphertextBytes = Base64.getDecoder().decode(ciphertext);

            // 生成密钥
            SecretKey secretKey = new SecretKeySpec(keyBytes, "AES");
            IvParameterSpec ivSpec = new IvParameterSpec(ivBytes);

            // 初始化解密器
            Cipher cipher = Cipher.getInstance("AES/CBC/PKCS7Padding", "BC");
            cipher.init(Cipher.DECRYPT_MODE, secretKey, ivSpec);

            // 解密
            byte[] plaintextBytes = cipher.doFinal(ciphertextBytes);

            return new String(plaintextBytes, "UTF-8");
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
    }

    public static void main(String[] args) throws Exception {

        // 给定的密钥和IV（ASCII字符串形式）
        String aesKey = "xxxx";  // 替换为实际的密钥
        String aesIv = "xxxx";   // 替换为实际的IV

        // 要加密的明文
        String plaintext = "18862278509";

        try {
            // 加密
            String ciphertext = encrypt(plaintext, aesKey, aesIv);
            System.out.println("加密后的密文: " + ciphertext);
        } catch (Exception e) {
            e.printStackTrace();
        }


//        // 要解密的密文（Base64编码的字符串）
//        String ciphertext = "ZwGZDEYPE2eOSsE6QYK65Q==";  // 替换为实际的密文
//
//        try {
//            // 解密
//            String plaintext = decrypt(ciphertext, aesKey, aesIv);
//            System.out.println("解密后的明文: " + plaintext);
//        } catch (Exception e) {
//            e.printStackTrace();
//        }


    }

    //region 返回hex

    /**
     * AES加密:CBC加密方式，Pkcs7填充方式
     *
     * @param plaintext
     * @param key
     * @return
     * @throws Exception
     */
    public static String encryptV2ToHex(String plaintext, String key) {
        try {
            // 密钥

            // 根据密钥生成SecretKeySpec对象
            SecretKeySpec secretKey = new SecretKeySpec(key.getBytes("UTF-8"), "AES");

            // 创建并初始化Cipher对象
            Cipher cipher = Cipher.getInstance("AES/ECB/PKCS7Padding", "BC");
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);

            // 加密数据
            byte[] encrypted = cipher.doFinal(plaintext.getBytes("UTF-8"));

            // 将加密后的字节数组转换为十六进制字符串
            StringBuilder hexBuilder = new StringBuilder();
            for (byte b : encrypted) {
                String hex = Integer.toHexString(0xff & b);
                if (hex.length() == 1) {
                    hexBuilder.append('0');
                }
                hexBuilder.append(hex);
            }
            return hexBuilder.toString();
        } catch (Exception ex) {
            throw new RuntimeException(ex);
        }

    }
    //endregion
}
