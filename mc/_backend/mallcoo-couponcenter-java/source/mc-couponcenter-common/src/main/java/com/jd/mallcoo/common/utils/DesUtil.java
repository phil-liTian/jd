package com.jd.mallcoo.common.utils;

import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.DESKeySpec;
import javax.crypto.spec.IvParameterSpec;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

/**
 * @author gelian
 * @date 2025/2/17
 */
public class DesUtil {


    /**
     * 密钥一
     */
    private final static String key1 = "!qw2Jl94";

    /**
     * 密钥二
     */
    private final static String key2 = "4O~kjd3t";

    /**
     * 密钥三
     */
    private final static String key3 = "F1d@4f9q";


    /**
     * 3DES 加密(基于DES，对一块数据用三个不同的密钥进行三次加密，强度更高)
     *
     * @param encryptString 待加密密文
     * @return 加密密文
     * @throws Exception
     */
    public static String DES3Encrypt(String encryptString) throws Exception {
        String text = "";
        text = DESEncryptV2(encryptString, key3);
        text = DESEncryptV2(text, key2);
        return text = DESEncryptV2(text, key2);
    }

    /**
     * 3DES 解密(基于DES，对一块数据用三个不同的密钥进行三次加密，强度更高)
     *
     * @param decryptString 待解密密文
     * @return 解密密文
     * @throws Exception
     */
    public static String DES3Decrypt(String decryptString) throws Exception {
        String text = "";
        text = DESDecryptV2(decryptString, key1);
        text = DESDecryptV2(text, key2);
        return text = DESDecryptV2(text, key3);
    }


    /**
     * DES 加密(数据加密标准，速度较快，适用于加密大量数据的场合)[3DES加密专用]
     *
     * @param encryptString 待加密的密文
     * @param encryptKey    加密的密钥
     * @return 加密的密文
     * @throws Exception
     */
    public static String DESEncryptV2(String encryptString, String encryptKey) throws Exception {
        if (encryptString == null || encryptString.isEmpty()) {
            throw new Exception("密文不得为空");
        }

        if (encryptKey == null || encryptKey.isEmpty()) {
            throw new Exception("密钥不得为空");
        }

        if (encryptKey.length() != 8) {
            throw new Exception("密钥必须为8位");
        }

        byte[] rgbIV = new byte[]{18, 52, 86, 120, -112, -85, -51, -17};
        IvParameterSpec iv = new IvParameterSpec(rgbIV);

        DESKeySpec desKeySpec = new DESKeySpec(encryptKey.getBytes(StandardCharsets.UTF_8));
        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DES");
        SecretKey secretKey = keyFactory.generateSecret(desKeySpec);

        Cipher cipher = Cipher.getInstance("DES/CBC/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, secretKey, iv);

        byte[] encryptedData = cipher.doFinal(encryptString.getBytes(StandardCharsets.UTF_8));
        return Base64.getEncoder().encodeToString(encryptedData);
    }

    /**
     * DES 解密(数据加密标准，速度较快，适用于加密大量数据的场合)[3DES加密专用]
     *
     * @param decryptString 待解密的密文
     * @param decryptKey    解密的密钥
     * @return 解密的密文
     * @throws Exception
     */
    public static String DESDecryptV2(String decryptString, String decryptKey) throws Exception {
        if (decryptString == null || decryptString.isEmpty()) {
            throw new Exception("密文不得为空");
        }

        if (decryptKey == null || decryptKey.isEmpty()) {
            throw new Exception("密钥不得为空");
        }

        if (decryptKey.length() != 8) {
            throw new Exception("密钥必须为8位");
        }

        byte[] rgbIV = new byte[]{18, 52, 86, 120, -112, -85, -51, -17};
        IvParameterSpec iv = new IvParameterSpec(rgbIV);

        DESKeySpec desKeySpec = new DESKeySpec(decryptKey.getBytes(StandardCharsets.UTF_8));
        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DES");
        SecretKey secretKey = keyFactory.generateSecret(desKeySpec);

        Cipher cipher = Cipher.getInstance("DES/CBC/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, secretKey, iv);

        byte[] decodedData = Base64.getDecoder().decode(decryptString);
        byte[] decryptedData = cipher.doFinal(decodedData);

        return new String(decryptedData, StandardCharsets.UTF_8);
    }

}
