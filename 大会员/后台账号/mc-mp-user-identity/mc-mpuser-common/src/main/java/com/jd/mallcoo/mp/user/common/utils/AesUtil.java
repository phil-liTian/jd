package com.jd.mallcoo.mp.user.common.utils;


import org.springframework.stereotype.Component;

import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.security.Key;
import java.security.spec.AlgorithmParameterSpec;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/20 11:07
 */
@Component
public class AesUtil {

    private static final String KEY_ALGORITHM = "AES";
    private static final String CIPHER_ALGORITHM = "AES/CBC/PKCS5Padding";
    private static final String hexString = "0123456789ABCDEF";
    private static int[] KEY = {61, 237, 93, 239, 54, 30, 173, 214, 153, 161, 198, 237, 17, 34, 211, 36, 218, 167, 121, 186, 208, 230, 202, 216, 166, 163, 186, 233, 166, 251, 168, 134};
    private static int[] IV = {216, 145, 0, 176, 189, 2, 165, 96, 231, 121, 169, 144, 129, 231, 40, 38};

    /**
     * 设置密钥
     */
    private static final byte[] AES_KEY = convertFromCSharp(KEY);

    /**
     * 设置向量 {0x12, 0x34, 0x56, 0x78, (byte) 0x90, (byte) 0xAB, (byte) 0xCD, (byte) 0xEF};
     */
    private static final byte[] AES_IV = convertFromCSharp(IV);

    /**
     * 加密算法的参数接口，IvParameterSpec是它的一个实现
     */
    private AlgorithmParameterSpec iv = null;
    private Key key = null;

    public AesUtil() {

    }

    private static byte[] convertFromCSharp(int[] data) {
        if (data == null || data.length == 0) {
            return null;
        }
        byte[] bytes = new byte[data.length];
        for (int i = 0; i < data.length; i++) {
            if (data[i] < 0 || data[i] > 255) {
                return null;
            } else if (data[i] <= 255 && data[i] >= 128) {
                bytes[i] = (byte) (data[i] - 256);
            } else {
                bytes[i] = (byte) data[i];
            }
        }
        return bytes;
    }

    public static String encrypt(String data) throws Exception {
        // 设置向量
        IvParameterSpec iv = new IvParameterSpec(AES_IV);
        // 得到密钥对象
        SecretKeySpec key = new SecretKeySpec(AES_KEY, "AES");
        // 得到加密对象Cipher
        Cipher enCipher = Cipher.getInstance(CIPHER_ALGORITHM);

        // 设置工作模式为加密模式，给出密钥和向量
        enCipher.init(Cipher.ENCRYPT_MODE, key, iv);
        byte[] pasByte = enCipher.doFinal(data.getBytes("utf-8"));
        return byteArrToHex(pasByte);
        //return Base64.getEncoder().encodeToString(pasByte);
    }

    public static String decrypt(String data) throws Exception {
//        DESKeySpec keySpec = new DESKeySpec(AES_KEY);// 设置密钥参数
//        AlgorithmParameterSpec iv = new IvParameterSpec(AES_IV);// 设置向量
//        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance(KEY_ALGORITHM);// 获得密钥工厂
//        Key key = keyFactory.generateSecret(keySpec);// 得到密钥对象
//        Cipher deCipher = Cipher.getInstance(CIPHER_ALGORITHM);

        // 设置向量
        IvParameterSpec iv = new IvParameterSpec(AES_IV);
        // 得到密钥对象
        SecretKeySpec key = new SecretKeySpec(AES_KEY, "AES");
        // 得到加密对象Cipher
        Cipher deCipher = Cipher.getInstance(CIPHER_ALGORITHM);

        deCipher.init(Cipher.DECRYPT_MODE, key, iv);
        //byte[] pasByte = deCipher.doFinal(Base64.getDecoder().decode(data));
        byte[] pasByte = deCipher.doFinal(hexToByteArr(data));

        return new String(pasByte, "UTF-8");
    }

    public static String byteArrToHex(byte... bytes) {
        char[] hexArray = hexString.toCharArray();
        char[] hexChars = new char[bytes.length * 2];
        for (int j = 0; j < bytes.length; j++) {
            int v = bytes[j] & 0xFF;
            hexChars[j * 2] = hexArray[v >>> 4];
            hexChars[j * 2 + 1] = hexArray[v & 0x0F];
        }
        return new String(hexChars);
    }

    public static byte[] hexToByteArr(String hex) {
        int len = (hex.length() / 2);
        byte[] result = new byte[len];
        char[] aChar = hex.toCharArray();

        for (int i = 0; i < len; i++) {
            int pos = i * 2;
            result[i] = (byte) (toByte(aChar[pos]) << 4 | toByte(aChar[pos + 1]));
        }
        return result;

    }

    public static byte toByte(char c) {
        byte b = (byte) hexString.indexOf(c);
        return b;
    }

}
