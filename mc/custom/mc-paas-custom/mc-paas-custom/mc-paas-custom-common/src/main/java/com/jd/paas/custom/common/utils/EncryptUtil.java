package com.jd.paas.custom.common.utils;

import com.alibaba.excel.util.StringUtils;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Base64;


/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:37
 * @Desc TODO
 */
public class EncryptUtil {
    /**
     * DES解密
     * @param encrypt 加密字符串
     * @param key 密钥(8位长度的字符串)
     * @param paddingMode 填充模式
     * @return 解密后的字符串
     */
    public static String DES64Decrypt(String encrypt, String key, String paddingMode) {
        if (!StringUtils.isEmpty(encrypt)) {
            try {
                byte[] data = Base64.getDecoder().decode(encrypt);
                byte[] bKey = key.substring(0, 8).getBytes();

                SecretKeySpec secretKey = new SecretKeySpec(bKey, "DES");
                Cipher cipher = Cipher.getInstance("DES/ECB/"+paddingMode);
                cipher.init(Cipher.DECRYPT_MODE, secretKey);

                byte[] result = cipher.doFinal(data);
                return new String(result).trim();
            } catch (Exception e) {
                // 解密失败
            }
        }
        return "";
    }

    /**
     * MD5加密示例
     */
    public static String md5EncryptTo16(String signStr) {

        MessageDigest md5Instance = null;
        try {
            md5Instance = MessageDigest.getInstance("MD5");
        } catch (NoSuchAlgorithmException e) {
            return "";
        }
        md5Instance.update(signStr.getBytes(StandardCharsets.UTF_8));
        byte[] source = md5Instance.digest();

        char[] hexDigits = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};
        int j = source.length;
        char[] str = new char[j * 2];
        int k = 0;
        for (byte byte0 : source) {
            str[k++] = hexDigits[byte0 >>> 4 & 0xf];
            str[k++] = hexDigits[byte0 & 0xf];
        }

        return new String(str).substring(8, 24);
    }
}
