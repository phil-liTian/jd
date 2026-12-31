package com.jd.mallcoo.open.common.utils;

import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.util.Base64Utils;

import javax.crypto.Cipher;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.spec.GCMParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.io.ByteArrayOutputStream;
import java.nio.charset.StandardCharsets;
import java.security.*;
import java.security.interfaces.RSAPrivateKey;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.HashMap;
import java.util.Map;

/**
 * 加解密工具类
 *
 * @author zhangzhiheng19
 */
public class EncryptionUtil {

    private static final Logger logger = LoggerFactory.getLogger(EncryptionUtil.class);

    /**
     * 加密模式
     */
    private static final String AES_GCM_NO_PADDING = "AES/GCM/NoPadding";

    /**
     * 加密模式
     */
    private static final String RSA_ECB_MODE = "RSA/ECB/OAEPWithSHA-1AndMGF1Padding";

    /**
     * RSA最大加密明文大小
     */
    private static final int MAX_ENCRYPT_BLOCK = 214;

    /**
     * RSA最大解密密文大小
     */
    private static final int MAX_DECRYPT_BLOCK = 256;

    /**
     * 生成AES密钥
     *
     * @param length 密钥长度
     * @return 密钥(BASE64编码)
     */
    public static String genAesSecretKey(int length) {

        try {
            KeyGenerator generator = KeyGenerator.getInstance("AES");
            //生成密钥的长度 可以修改为128, 192或256
            generator.init(length);
            SecretKey secretKey = generator.generateKey();
            byte[] bytes = secretKey.getEncoded();
            return Base64Utils.encodeToString(bytes);
        } catch (NoSuchAlgorithmException e) {
            logger.error("genAesSecretKey", e);
            throw new BizException(BizCodeEnum.GENERATE_SECRET_KEY_ERROR);
        }
    }

    /**
     * AES加密
     *
     * @param content  待加密数据
     * @param keyStr   密钥(Base64编码)
     * @param randomIV 随机字符串向量(Base64编码)
     */
    public static String aesGcmEncrypt(String content, String keyStr, String randomIV) throws Exception {

        SecretKey secretKey = new SecretKeySpec(Base64Utils.decodeFromString(keyStr), "AES");

        Cipher cipher = Cipher.getInstance(AES_GCM_NO_PADDING);
        cipher.init(Cipher.ENCRYPT_MODE, secretKey, new GCMParameterSpec(128, Base64Utils.decodeFromString(randomIV)));

        byte[] encryptData = cipher.doFinal(content.getBytes(StandardCharsets.UTF_8));
        return Base64Utils.encodeToString(encryptData);
    }

    /**
     * AES解密
     *
     * @param ciphertext 已加密数据(Base64编码)
     * @param keyStr     密钥(Base64编码)
     * @param randomIV   随机字符串向量(Base64编码)
     */
    public static String aesGcmDecrypt(String ciphertext, String keyStr, String randomIV) throws Exception {

        SecretKey secretKey = new SecretKeySpec(Base64Utils.decodeFromString(keyStr), "AES");

        Cipher cipher = Cipher.getInstance(AES_GCM_NO_PADDING);
        cipher.init(Cipher.DECRYPT_MODE, secretKey, new GCMParameterSpec(128, Base64Utils.decodeFromString(randomIV)));

        byte[] decryptData = cipher.doFinal(Base64Utils.decodeFromString(ciphertext));
        return new String(decryptData, StandardCharsets.UTF_8);
    }

    /**
     * 生成随机初始向量
     *
     * @param numBytes
     * @return
     */
    public static String getRandomNonce(int numBytes) {

        byte[] nonce = new byte[numBytes];
        new SecureRandom().nextBytes(nonce);
        return Base64Utils.encodeToString(nonce);
    }

    /**
     * 生成RSA公私钥对
     */
    public static Map<String, String> genRsaSecretKey() {

        // KeyPairGenerator类用于生成公钥和私钥对，基于RSA算法生成对象
        KeyPairGenerator keyPairGen = null;
        try {
            keyPairGen = KeyPairGenerator.getInstance("RSA");
        } catch (NoSuchAlgorithmException e) {
            logger.error("genRsaSecretKey", e);
            throw new BizException(BizCodeEnum.GENERATE_SECRET_KEY_ERROR);
        }

        // 初始化密钥对生成器
        keyPairGen.initialize(2048);
        // 生成一个密钥对，保存在keyPair中
        KeyPair keyPair = keyPairGen.generateKeyPair();

        // 得到公钥
        RSAPublicKey publicKey = (RSAPublicKey) keyPair.getPublic();
        String publicKeyStr = Base64Utils.encodeToString(publicKey.getEncoded());

        // 得到私钥
        RSAPrivateKey privateKey = (RSAPrivateKey) keyPair.getPrivate();
        String privateKeyStr = Base64Utils.encodeToString((privateKey.getEncoded()));

        Map<String, String> keyMap = new HashMap<>(4);
        // 将公钥和私钥保存到Map
        keyMap.put("PublicKey", publicKeyStr);
        keyMap.put("PrivateKey", privateKeyStr);
        return keyMap;
    }

    /**
     * RSA加密
     *
     * @param content   准备加密的数据
     * @param publicKey 公钥(BASE64编码)
     * @return 加密后数据(BASE64编码)
     */
    public static String rsaEncryptOAEP(String content, String publicKey) {


        try (ByteArrayOutputStream out = new ByteArrayOutputStream()) {
            //base64编码的公钥
            byte[] decoded = Base64Utils.decodeFromString(publicKey);
            RSAPublicKey pubKey = (RSAPublicKey) KeyFactory.getInstance("RSA").generatePublic(new X509EncodedKeySpec(decoded));

            // RSA加密
            Cipher cipher = Cipher.getInstance(RSA_ECB_MODE);
            cipher.init(Cipher.ENCRYPT_MODE, pubKey);

            byte[] data = content.getBytes(StandardCharsets.UTF_8);
            int inputLen = data.length;
            int offSet = 0;
            byte[] cache;
            int i = 0;

            // 对数据分段加密
            while (inputLen - offSet > 0) {
                if (inputLen - offSet > MAX_ENCRYPT_BLOCK) {
                    cache = cipher.doFinal(data, offSet, MAX_ENCRYPT_BLOCK);
                } else {
                    cache = cipher.doFinal(data, offSet, inputLen - offSet);
                }
                out.write(cache, 0, cache.length);
                i++;
                offSet = i * MAX_ENCRYPT_BLOCK;
            }

            byte[] encryptedData = out.toByteArray();
            return Base64Utils.encodeToString(encryptedData);
        } catch (Exception e) {
            logger.error("rsaEncryptOAEP", e);
            throw new BizException(BizCodeEnum.ENCRYPT_ERROR);
        }
    }

    /**
     * RSA解密
     *
     * @param ciphertext 已加密数据(BASE64编码)
     * @param privateKey 私钥(BASE64编码)
     * @return
     */
    public static String rsaDecryptOAEP(String ciphertext, String privateKey) {

        try (ByteArrayOutputStream out = new ByteArrayOutputStream()) {
            //base64编码的私钥
            byte[] decoded = Base64Utils.decodeFromString(privateKey);
            RSAPrivateKey priKey = (RSAPrivateKey) KeyFactory.getInstance("RSA").generatePrivate(new PKCS8EncodedKeySpec(decoded));

            //RSA解密
            Cipher cipher = Cipher.getInstance(RSA_ECB_MODE);
            cipher.init(Cipher.DECRYPT_MODE, priKey);

            byte[] encryptedData = Base64Utils.decodeFromString(ciphertext);
            int inputLen = encryptedData.length;
            int offSet = 0;
            byte[] cache;
            int i = 0;
            // 对数据分段解密
            while (inputLen - offSet > 0) {
                if (inputLen - offSet > MAX_DECRYPT_BLOCK) {
                    cache = cipher.doFinal(encryptedData, offSet, MAX_DECRYPT_BLOCK);
                } else {
                    cache = cipher.doFinal(encryptedData, offSet, inputLen - offSet);
                }
                out.write(cache, 0, cache.length);
                i++;
                offSet = i * MAX_DECRYPT_BLOCK;
            }
            byte[] decryptedData = out.toByteArray();
            return new String(decryptedData, StandardCharsets.UTF_8);
        } catch (Exception e) {
            logger.error("rsaDecryptOAEP", e);
            throw new BizException(BizCodeEnum.DECRYPT_ERROR);
        }
    }

    public static void main(String[] args) throws Exception {

        String content = "AES-GCM是一种NIST标准的认证加密算法，是一种能够同时保证数据的保密性、完整性和真实性的一种加密模式。它最广泛的应用是在TLS中。";

        // AES加解密
        var aesSecretKey = genAesSecretKey(256);
        System.out.println("AES密钥：" + aesSecretKey);

        var iv = getRandomNonce(12);
        System.out.println("加密使用的随机串初始化向量：" + iv);

        // AES加密
        var aesEncryptStr = aesGcmEncrypt(content, aesSecretKey, iv);
        System.out.println("AES加密后数据：" + aesEncryptStr);

        // AES解密
        var aesDecryptStr = aesGcmDecrypt(aesEncryptStr, aesSecretKey, iv);
        System.out.println("AES解密后数据：" + aesDecryptStr);

        // RSA加解密
        var rsaKeyMap = genRsaSecretKey();
        var rsaPubKey = rsaKeyMap.get("PublicKey");
        var rsaPriKey = rsaKeyMap.get("PrivateKey");
        System.out.println("RSA公钥：" + rsaPubKey);
        System.out.println("RSA私钥：" + rsaPriKey);

        // RSA加密
        var rsaEncryptStr = rsaEncryptOAEP(content, rsaPubKey);
        System.out.println("RSA加密后数据：" + rsaEncryptStr);

        // RSA解密
        var rsaDecryptStr = rsaDecryptOAEP(rsaEncryptStr, rsaPriKey);
        System.out.println("RSA解密后数据：" + rsaDecryptStr);

        System.out.println(aesGcmDecrypt("S3VlqCd04Cwjj7b0mYnUZw39xaQLEU3angJbhCzeF0iPAEU=", "uYhpJpR56QVodyGA21X7Zt4JHdLXEeefN62o/8xpo6g=", "EZ60bmuTL0e0jRNH"));
    }

}
