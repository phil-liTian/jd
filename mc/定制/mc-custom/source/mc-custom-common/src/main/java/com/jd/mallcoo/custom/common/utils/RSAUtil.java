package com.jd.mallcoo.custom.common.utils;

import cn.hutool.core.util.ObjectUtil;
import org.bouncycastle.pqc.jcajce.provider.lms.BCLMSPrivateKey;

import javax.crypto.BadPaddingException;
import javax.crypto.Cipher;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;
import java.io.UnsupportedEncodingException;
import java.security.*;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.InvalidKeySpecException;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.*;

/**
 * @Author penghaiqing3
 * @Date 2025/12/23 13:42
 * @Desc TODO
 */
public class RSAUtil {
    private static final String ALGORITHM = "RSA";
    private static final int KEY_SIZE = 1024;

    /**
     * 生成RSA密钥对
     * @return 包含公钥和私钥的数组[publicKey, privateKey]
     */
    public static String[] generateKeyPair() throws Exception {
        KeyPairGenerator keyPairGen = KeyPairGenerator.getInstance(ALGORITHM);
        keyPairGen.initialize(KEY_SIZE);
        KeyPair keyPair = keyPairGen.generateKeyPair();

        PublicKey publicKey = keyPair.getPublic();
        PrivateKey privateKey = keyPair.getPrivate();

        String publicKeyStr = Base64.getEncoder().encodeToString(publicKey.getEncoded());
        String privateKeyStr = Base64.getEncoder().encodeToString(privateKey.getEncoded());

        return new String[]{publicKeyStr, privateKeyStr};
    }


    /**
     * 生成待签名字符串（参数排序并拼接）
     * @param params 请求参数键值对
     * @return 待签名字符串
     */
    public static String buildSigningString(Map<String, Object> params) {
        // 移除已存在的sign参数，避免重复签名[1](@ref)
        params.remove("sign");

        // 过滤空值并按Key的ASCII码升序排序[1](@ref)
        List<String> keys = new ArrayList<>(params.keySet());
        Collections.sort(keys);

        // 拼接键值对
        StringBuilder content = new StringBuilder();
        for (int i = 0; i < keys.size(); i++) {
            String key = keys.get(i);
            Object value = params.get(key);
            if (value != null && ObjectUtil.isNotEmpty(value)) {
                if (i > 0) content.append("&");
                content.append(key).append("=").append(value);
            }
        }
        return content.toString();
    }

    /**
     * 生成待签名字符串（参数拼接）
     * @param params 请求参数键值对
     * @return 待签名字符串
     */
    public static String buildSigningStringNotSort(Map<String, Object> params) {
        // 移除已存在的sign参数，避免重复签名[1](@ref)
        params.remove("sign");

        // 过滤空值并按Key的ASCII码升序排序[1](@ref)
        List<String> keys = new ArrayList<>(params.keySet());
        // 拼接键值对
        StringBuilder content = new StringBuilder();
        for (int i = 0; i < keys.size(); i++) {
            String key = keys.get(i);
            Object value = params.get(key);
            if (value != null && ObjectUtil.isNotEmpty(value)) {
                if (i > 0) content.append("&");
                content.append(key).append("=").append(value);
            }
        }
        return content.toString();
    }

    /**
     * 使用私钥生成RSA签名
     * @param data 待签名字符串
     * @param privateKey 私钥对象
     * @return Base64编码的签名
     */
    public static String generateSignature(String data, PrivateKey privateKey) {
        try {
            Signature signature = Signature.getInstance("SHA256withRSA");
            signature.initSign(privateKey);
            signature.update(data.getBytes("UTF-8"));
            byte[] signBytes = signature.sign();
            return Base64.getEncoder().encodeToString(signBytes);
        } catch (Exception e) {
            return "";
        }
    }

    /**
     * 使用公钥验证RSA签名
     * @param data 原始数据字符串
     * @param sign Base64编码的签名
     * @param publicKey 公钥对象
     * @return 验证结果
     */
    public static boolean verifySignature(String data, String sign, PublicKey publicKey) throws Exception {
        Signature signature = Signature.getInstance("SHA256withRSA");
        signature.initVerify(publicKey);
        signature.update(data.getBytes("UTF-8"));
        byte[] signBytes = Base64.getDecoder().decode(sign);
        return signature.verify(signBytes);
    }

    /**
     * 将Base64编码的公钥字符串转换为PublicKey对象
     * @param publicKeyStr Base64编码的公钥字符串
     * @return PublicKey对象
     */
    public static PublicKey getPublicKey(String publicKeyStr) {
        try {
            // 1. 将Base64字符串解码为字节数组
            byte[] keyBytes = Base64.getDecoder().decode(publicKeyStr);

            // 2. 创建X.509编码密钥规范
            X509EncodedKeySpec keySpec = new X509EncodedKeySpec(keyBytes);

            // 3. 获取RSA密钥工厂并生成公钥
            KeyFactory keyFactory = KeyFactory.getInstance("RSA");
            return keyFactory.generatePublic(keySpec);
        } catch (Exception e) {
           return null;
        }
    }

    /**
     * 将Base64编码的私钥字符串转换为PrivateKey对象
     * @param privateKeyStr Base64编码的私钥字符串
     * @return PrivateKey对象
     */
    public static PrivateKey getPrivateKey(String privateKeyStr)  {
        try {
            // 1. 将Base64字符串解码为字节数组
            byte[] keyBytes = Base64.getDecoder().decode(privateKeyStr);

            // 2. 创建PKCS#8编码密钥规范
            PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(keyBytes);

            // 3. 获取RSA密钥工厂并生成私钥
            KeyFactory keyFactory = KeyFactory.getInstance("RSA");
            return keyFactory.generatePrivate(keySpec);
        } catch (Exception e) {
            return null;
        }
    }

    public static void main(String[] args) throws Exception {
        // 生成密钥对
        String[] keyPair = generateKeyPair();
        String publicKey = keyPair[0];
        String privateKey = keyPair[1];

        System.out.println("公钥: " + publicKey);
        System.out.println("私钥: " + privateKey);

        // 测试加密解密
        String originalData = "需要加密的敏感数据";
        System.out.println("原始数据: " + originalData);

        // 私钥加密
        Map<String, Object> parameter = new HashMap<>();
        parameter.put("phone", "13700000001");
        String encryptPhone = encryptWithUrlSafeBase64(JsonUtil.obj2String(parameter), getPublicKey(publicKey));

        // 公钥解密
        String decryptedData = decryptWithUrlSafeBase64(encryptPhone, getPrivateKey(privateKey));
        System.out.println("解密后数据: " + decryptedData);
       /* String encryptedData = encryptByPrivateKey(originalData, privateKey);
        System.out.println("加密后数据: " + encryptedData);

        // 公钥解密
        String decryptedData = decryptByPublicKey(encryptedData, publicKey);
        System.out.println("解密后数据: " + decryptedData);

        // 验证加解密结果
        System.out.println("加解密结果验证: " + originalData.equals(decryptedData));*/
    }

    /**
     * 使用URL安全的Base64编码进行RSA 公钥加密
     * @param plainText 明文
     * @param publicKey 公钥
     * @return URL安全的Base64编码密文
     */
    public static String encryptWithUrlSafeBase64(String plainText, PublicKey publicKey) throws Exception {
        Cipher cipher = Cipher.getInstance("RSA");
        cipher.init(Cipher.ENCRYPT_MODE, publicKey);
        byte[] encryptedBytes = cipher.doFinal(plainText.getBytes("UTF-8"));

        // 使用URL安全的编码器（无需填充）
        return Base64.getUrlEncoder().withoutPadding().encodeToString(encryptedBytes);
    }

    /**
     * 使用URL安全的Base64编码进行RSA 私钥解密
     * @param encryptedText 密文
     * @param privateKey 私钥
     * @return 明文
     */
    public static String decryptWithUrlSafeBase64(String encryptedText, PrivateKey privateKey) {
        try {
            // 使用URL安全的解码器
            byte[] encryptedBytes = Base64.getUrlDecoder().decode(encryptedText);

            Cipher cipher = Cipher.getInstance("RSA");
            cipher.init(Cipher.DECRYPT_MODE, privateKey);
            byte[] decryptedBytes = cipher.doFinal(encryptedBytes);

            return new String(decryptedBytes, "UTF-8");
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * getPublicKeyByStr
     *
     * @param publicKeyStr
     * @throws Exception
     */
    public static RSAPublicKey getPublicKeyByStr(String publicKeyStr)
            throws GeneralSecurityException {
        try {
            byte[] buffer = Base64.getDecoder().decode(publicKeyStr);
            KeyFactory keyFactory = KeyFactory.getInstance("RSA");
            X509EncodedKeySpec keySpec = new X509EncodedKeySpec(buffer);
            return (RSAPublicKey) keyFactory.generatePublic(keySpec);
        } catch (Exception e) {
            e.printStackTrace();
            throw new GeneralSecurityException(e);
        }
    }

    /**
     * 公钥加密过程
     *
     * @param publicKey
     * @param plainTextData
     * @return
     * @throws Exception
     */
    private static byte[] encrypt(RSAPublicKey publicKey, byte[] plainTextData)
            throws GeneralSecurityException {
        if (publicKey == null) {
            throw new GeneralSecurityException("加密公钥为空, 请设置");
        }
        Cipher cipher = null;
        try {
            // 使用默认RSA
            cipher = Cipher.getInstance("RSA");
            cipher.init(Cipher.ENCRYPT_MODE, publicKey);
            byte[] output = cipher.doFinal(plainTextData);
            return output;
        } catch (Exception e) {
            throw new GeneralSecurityException(e);
        }
    }

    /**
     * 公钥加密过程
     *
     * @param publicKey     公钥 base64转码串
     * @param plainTextData 明文数据
     * @return 加密结果Base64转码串
     * @throws Exception 加密过程中的异常信息
     */
    public static String encryptForBase64(String publicKey, byte[] plainTextData)
            throws Exception {
        RSAPublicKey rsaPublicKey = getPublicKeyByStr(publicKey);
        byte[] encryptedData = encrypt(rsaPublicKey, plainTextData);
        return Base64.getEncoder().encodeToString(encryptedData);
    }

}
