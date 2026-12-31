package com.jd.paas.custom.common.utils;

import org.bouncycastle.jce.provider.BouncyCastleProvider;

import javax.crypto.Cipher;
import java.security.KeyFactory;
import java.security.PrivateKey;
import java.security.PublicKey;
import java.security.Security;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.Base64;

/**
 * @Author penghaiqing3
 * @Date 2025/8/14 19:17
 * @Desc TODO
 */
public class RsaUtil {

    static {
        // 添加BouncyCastle作为安全提供者
        Security.addProvider(new BouncyCastleProvider());
    }

    /**
     * 从Base64编码的字符串中加载私钥
     *
     * @param privateKeyBase64 Base64编码的私钥字符串
     * @return 私钥对象
     * @throws Exception 如果加载失败
     */
    public static PrivateKey loadPrivateKey(String privateKeyBase64) throws Exception {
        // 移除PEM格式的头尾
        String privateKeyPEM = privateKeyBase64
                .replace("-----BEGIN PRIVATE KEY-----", "")
                .replace("-----END PRIVATE KEY-----", "")
                .replace("-----BEGIN RSA PRIVATE KEY-----", "")
                .replace("-----END RSA PRIVATE KEY-----", "")
                .replaceAll("\\s", "");

        // 解码Base64
        byte[] privateKeyBytes = Base64.getDecoder().decode(privateKeyPEM);

        // 创建PKCS8密钥规范
        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(privateKeyBytes);

        // 获取RSA密钥工厂
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");

        // 生成私钥
        return keyFactory.generatePrivate(keySpec);
    }

    /**
     * 从Base64编码的字符串中加载公钥
     *
     * @param publicKeyBase64 Base64编码的公钥字符串
     * @return 公钥对象
     * @throws Exception 如果加载失败
     */
    public static PublicKey loadPublicKey(String publicKeyBase64) throws Exception {
        // 移除PEM格式的头尾
        String publicKeyPEM = publicKeyBase64
                .replace("-----BEGIN PUBLIC KEY-----", "")
                .replace("-----END PUBLIC KEY-----", "")
                .replaceAll("\\s", "");

        // 解码Base64
        byte[] publicKeyBytes = Base64.getDecoder().decode(publicKeyPEM);

        // 创建X509密钥规范
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(publicKeyBytes);

        // 获取RSA密钥工厂
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");

        // 生成公钥
        return keyFactory.generatePublic(keySpec);
    }

    /**
     * 使用私钥解密数据
     *
     * @param encryptedData Base64编码的加密数据
     * @param privateKey    私钥对象
     * @return 解密后的字符串
     * @throws Exception 如果解密失败
     */
    public static String decrypt(String encryptedData, PrivateKey privateKey) throws Exception {
        // 解码Base64
        byte[] encryptedBytes = Base64.getDecoder().decode(encryptedData);

        // 创建Cipher对象
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");

        // 初始化为解密模式
        cipher.init(Cipher.DECRYPT_MODE, privateKey);

        // 解密数据
        byte[] decryptedBytes = cipher.doFinal(encryptedBytes);

        // 返回解密后的字符串
        return new String(decryptedBytes);
    }

    /**
     * 使用公钥加密数据
     *
     * @param data      要加密的数据
     * @param publicKey 公钥对象
     * @return Base64编码的加密数据
     * @throws Exception 如果加密失败
     */
    public static String encrypt(String data, PublicKey publicKey) throws Exception {
        // 创建Cipher对象
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");

        // 初始化为加密模式
        cipher.init(Cipher.ENCRYPT_MODE, publicKey);

        // 加密数据
        byte[] encryptedBytes = cipher.doFinal(data.getBytes());

        // 返回Base64编码的加密数据
        return Base64.getEncoder().encodeToString(encryptedBytes);
    }

    /**
     * 使用私钥签名（加密）数据
     *
     * @param data       要签名的数据
     * @param privateKey 私钥对象
     * @return Base64编码的签名数据
     * @throws Exception 如果签名失败
     */
    public static String sign(String data, PrivateKey privateKey) throws Exception {
        // 创建Cipher对象
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");

        // 初始化为加密模式
        cipher.init(Cipher.ENCRYPT_MODE, privateKey);

        // 加密数据
        byte[] signedBytes = cipher.doFinal(data.getBytes());

        // 返回Base64编码的签名数据
        return Base64.getEncoder().encodeToString(signedBytes);
    }

    /**
     * 使用公钥验证（解密）签名
     *
     * @param signedData Base64编码的签名数据
     * @param publicKey  公钥对象
     * @return 验证后的原始数据
     * @throws Exception 如果验证失败
     */
    public static String verify(String signedData, PublicKey publicKey) throws Exception {
        // 解码Base64
        byte[] signedBytes = Base64.getDecoder().decode(signedData);

        // 创建Cipher对象
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");

        // 初始化为解密模式
        cipher.init(Cipher.DECRYPT_MODE, publicKey);

        // 解密数据
        byte[] verifiedBytes = cipher.doFinal(signedBytes);

        // 返回验证后的字符串
        return new String(verifiedBytes);
    }
}