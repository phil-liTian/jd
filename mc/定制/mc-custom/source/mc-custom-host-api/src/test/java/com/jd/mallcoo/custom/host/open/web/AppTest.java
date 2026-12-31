package com.jd.mallcoo.custom.host.open.web;

import com.jd.mallcoo.custom.common.utils.JsonUtil;
import org.junit.Test;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import javax.crypto.*;
import javax.crypto.spec.SecretKeySpec;
import java.io.UnsupportedEncodingException;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.MessageDigest;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.Base64;
import java.util.HashMap;
import java.util.Map;

import static org.junit.Assert.*;

/**
 * Unit test for simple App.
 */
public class AppTest
{
    /**
     * Rigorous Test :-)
     */
    @Test
    public void shouldAnswerWithTrue()
    {
        assertTrue( true );
    }

    @Test
    public void xhjTest() throws Exception {
        byte[] key ="QWJjZDEyMzRBYmNkMTIzNEFiY2QxMjM0".getBytes(StandardCharsets.UTF_8);
        SecretKeySpec secretKey = new SecretKeySpec(key, "AES");
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        long timestampInSeconds = 1740363822;
        var phonePrefix = "852";
        var phone ="12345678";
        // 构造 JSON 字符串
        Map<String, Object> map = new HashMap<>();
        map.put("phone", phone);
        map.put("phone_prefix", phonePrefix);
        map.put("timestamp", timestampInSeconds);
        cipher.init(Cipher.ENCRYPT_MODE, secretKey);
        // 加密
        byte[] ciphertext1 = cipher.doFinal(JsonUtil.obj2String(map).getBytes(StandardCharsets.UTF_8));
        String ciphertextBase641 = Base64.getEncoder().encodeToString(ciphertext1);
        System.out.println(base64ToBase64Url(ciphertextBase641));
        //region signToken
        String sha256Hash = sha256(JsonUtil.obj2String(map));
        System.out.println(base64ToBase64Url(Base64.getEncoder().encodeToString(cipher.doFinal(sha256Hash.getBytes(StandardCharsets.UTF_8)))));
    }

    /**
     * 计算字符串的SHA256哈希值
     */
    public static String sha256(String input) throws Exception {
        MessageDigest digest = MessageDigest.getInstance("SHA-256");
        byte[] hashBytes = digest.digest(input.getBytes(StandardCharsets.UTF_8));
        return bytesToHex(hashBytes);
    }

//    /**
//     * 字节数组转十六进制字符串
//     */
//    public static String bytesToHex(byte[] bytes) {
//        StringBuilder sb = new StringBuilder();
//        for (byte b : bytes) {
//            sb.append(String.format("%02x", b));
//        }
//        return sb.toString();
//    }
    @Test
    public void AESTest() throws Exception {
        //明文
        String text="京FT2456";
        //秘钥(需要使用长度为16、24或32的字节数组作为AES算法的密钥，否则就会遇到java.security.InvalidKeyException异常)
        String key="0123456789HuiJu";
        //加密，生成密文
        String base64Encrypted =AESEncryptDemo(text,key);

        System.out.println(base64Encrypted);
        //解密，获取明文
        String text2 = AESDecryptDemo(base64Encrypted,key);

        System.out.println(text2);
    }
    /**
     * AES算法解密
     * @Param:base64Encrypted密文
     * @Param:key密钥
     * */
    private String AESDecryptDemo(String base64Encrypted,String key)throws Exception{
        // 创建AES解密算法实例
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        SecretKeySpec keySpec = new SecretKeySpec(getAesKey(key.getBytes()), "AES");

        // 初始化为解密模式，并将密钥注入到算法中
        cipher.init(Cipher.DECRYPT_MODE, keySpec);

        // 将Base64编码的密文解码
        byte[] encrypted = Base64.getDecoder().decode(base64Encrypted);

        // 解密
        byte[] decrypted = cipher.doFinal(encrypted);
        return new String(decrypted);
    }
    /**
     * AES算法加密
     * @Param:text原文
     * @Param:key密钥
     * */
    private String AESEncryptDemo(String text,String key) throws Exception {
        // 创建AES加密算法实例(根据传入指定的秘钥进行加密)
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        SecretKeySpec keySpec = new SecretKeySpec(getAesKey(key.getBytes()), "AES");

        // 初始化为加密模式，并将密钥注入到算法中
        cipher.init(Cipher.ENCRYPT_MODE, keySpec);

        // 将传入的文本加密
        byte[] encrypted = cipher.doFinal(text.getBytes());

        //生成密文
        // 将密文进行Base64编码，方便传输
        return Base64.getEncoder().encodeToString(encrypted);
    }

    public static byte[] getAesKey(byte[] keyArray) {
        byte[] newArray = new byte[16]; // 创建一个长度为16的新字节数组

        if (keyArray.length < 16) { // 检查输入的密钥数组是否少于16个字节
            for (int i = 0; i < newArray.length; i++) {
                if (i >= keyArray.length) {
                    newArray[i] = 0;
                } else {
                    newArray[i] = keyArray[i];
                }
            }
        } else {
            newArray = keyArray;
        }

        return newArray;
    }


    @Test
    public  void splitTest(){
        String str = "11116|10232";
        String delimiter = "\\|"; // 定义分隔符
        String[] parts = str.split(delimiter); // 使用分隔符分割字符串

        // 输出分割后的数组元素
        System.out.println("第一部分: " + parts[0]);
        System.out.println("第二部分: " + parts[1]);
    }

    @Test
    public void demo(){
        try {
            // 密钥（不进行Base64解码，确保长度为32字节）
            String keyString = "QWJjZDEyMzRBYmNkMTIzNEFiY2QxMjM0";
            byte[] key = keyString.getBytes(StandardCharsets.UTF_8);
            if (key.length > 32) {
                byte[] truncatedKey = new byte[32];
                System.arraycopy(key, 0, truncatedKey, 0, 32);
                key = truncatedKey;
            } else if (key.length < 32) {
                byte[] paddedKey = new byte[32];
                System.arraycopy(key, 0, paddedKey, 0, key.length);
                for (int i = key.length; i < 32; i++) {
                    paddedKey[i] = 0;
                }
                key = paddedKey;
            }
            //System.out.println("密钥长度: " + key.length + " 字节");
            //System.out.println("密钥: " + Base64.getEncoder().encodeToString(key));
            //
            //// 密文（Base64 解码）
            //String ciphertextBase64 = "29hsIuv7VFcGspMgE2+6dbSA5FZdvz0JOPf7oV7stp+LbVt/fOjL6i/ZvJbFAKe567RLdN3cG5i1DgNMh41cJA8uytYMO2Xg1qBo2zRizz8=";
            //byte[] ciphertext = Base64.getDecoder().decode(ciphertextBase64);
            //System.out.println("密文长度: " + ciphertext.length + " 字节");

            // 创建 AES 解密器（ECB模式）
            SecretKeySpec secretKey = new SecretKeySpec(key, "AES");
            Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
            //cipher.init(Cipher.DECRYPT_MODE, secretKey);

            //// 解密
            //byte[] plaintext = cipher.doFinal(ciphertext);
            //System.out.println("解密成功！");

            // 输出解密后的明文
            //System.out.println("\n解密后的结果:");
            //String result=new String(plaintext, StandardCharsets.UTF_8);
            //System.out.println(new String(plaintext, StandardCharsets.UTF_8));

           //加密
            // 创建 AES 加密器（ECB模式）
            //SecretKeySpec secretKey = new SecretKeySpec(key, "AES");
            //Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
            long timestampInSeconds = System.currentTimeMillis() / 1000;

            // 构造 JSON 字符串
            var result= String.format(
                    "{\"phone\":\"18656310853\",\"phone_prefix\":\"86\",\"timestamp\":%d}",
                    timestampInSeconds
            );
            System.out.println("\n加密前的结果:");
            System.out.println(result);
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);

            // 加密
            byte[] ciphertext1 = cipher.doFinal(result.getBytes(StandardCharsets.UTF_8));
            System.out.println("加密成功！");
            // 输出加密后的密文（Base64编码）
            String ciphertextBase641 = Base64.getEncoder().encodeToString(ciphertext1);
            System.out.println("\n加密后的结果（Base64编码）:");
            System.out.println(ciphertextBase641);

            System.out.println("转换后的 Base64 URL 字符串: " + base64ToBase64Url(ciphertextBase641));

        } catch (Exception e) {
            System.out.println("解密失败: " + e.getMessage());
            e.printStackTrace();
        }
    }

    public static String base64ToBase64Url(String base64String) {
        // 替换特殊字符
        String base64UrlString = base64String.replace('+', '-').replace('/', '_');

        // 去掉尾部的 '=' 填充字符
        while (base64UrlString.endsWith("=")) {
            base64UrlString = base64UrlString.substring(0, base64UrlString.length() - 1);
        }

        return base64UrlString;
    }
    @Test
    public void decryptDemo() throws Exception {
        // 密钥（API Secret）
       // String apiSecret = "Abcd1234Abcd1234";
        // 加密后的数据（Base64URL编码）
        String encryptedData = "29hsIuv7VFcGspMgE2+6dbSA5FZdvz0JOPf7oV7stp+LbVt/fOjL6i/ZvJbFAKe567RLdN3cG5i1DgNMh41cJA8uytYMO2Xg1qBo2zRizz8=";

        // 将URL安全的Base64编码转换为标准Base64编码
        encryptedData = encryptedData.replace("_", "+").replace("-", "/");
        // 输出加密后的数据
        System.out.println("加密后的数据 (Base64): " + encryptedData.length());
        // 密钥（必须是32字节，即256位）
        String keyString = "Abcd1234Abcd1234";
        byte[] keyBytes = keyString.getBytes("UTF-8");

        // 密文（需要是Base64编码的字符串）
        //String encryptedData = "你的Base64编码的密文";
        byte[] encryptedBytes = Base64.getDecoder().decode(encryptedData);

        // 创建AES密钥
        SecretKeySpec secretKeySpec = new SecretKeySpec(keyBytes, "AES");

        // 创建解密Cipher
        Cipher cipher = Cipher.getInstance("AES/ECB/NoPadding");
        cipher.init(Cipher.DECRYPT_MODE, secretKeySpec);

        // 解密数据
        byte[] decryptedBytes = cipher.doFinal(encryptedBytes);
        String decryptedData = new String(decryptedBytes, "UTF-8");

        // 输出解密结果
        System.out.println("解密后的数据: " + decryptedData);

        String decryptedData1 = new String(decryptedBytes, "ISO-8859-1");
        System.out.println("解密后的数据 (ISO-8859-1): " + decryptedData1);

        String decryptedData2= new String(decryptedBytes, "GBK");
        System.out.println("解密后的数据 (GBK): " + decryptedData2);

        // Base64编码的密钥
        String base64Key = "QWJjZDEyMzRBYmNkMTIzNEFiY2QxMjM0";

        // 解码为字节数组
        byte[] keyBytes1 = Base64.getDecoder().decode(base64Key);

        // 打印解码后的密钥长度
        System.out.println("解码后的密钥长度: " + keyBytes1.length);

        // 打印解码后的密钥内容
        System.out.println("解码后的密钥内容: " + new String(keyBytes1));
    }

    @Test
    public void getpubKeyAndpubKey() throws NoSuchAlgorithmException {
        KeyPairGenerator keyPair = KeyPairGenerator.getInstance("RSA");
        keyPair.initialize(1023);
        KeyPair kp = keyPair.generateKeyPair();
        //公钥
        System.out.println(bytesToHex(kp.getPublic().getEncoded()));
        //私钥
        System.out.println(bytesToHex(kp.getPrivate().getEncoded()));
    }
    private static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder(bytes.length * 2);
        for (byte b : bytes) {
            sb.append(String.format("%02x", b & 0xFF));
        }
        return sb.toString();
    }
    @Test
    public void encryptDemo() throws UnsupportedEncodingException, NoSuchPaddingException, NoSuchAlgorithmException, InvalidKeyException, IllegalBlockSizeException, BadPaddingException {
// 密钥（32字节，即256位）
        String keyString = "Abcd1234Abcd1234Abcd1234Abcd1234";
        byte[] keyBytes = keyString.getBytes("UTF-8");
        SecretKeySpec secretKeySpec = new SecretKeySpec(keyBytes, "AES");

        // 需要加密的数据
        String plainText = "Hello, World! This is a test message.";
        Map<String,Object> map = new HashMap<>();
        map.put("phone","12345678");
        map.put("phone_prefix","852");
        map.put("timestamp",1740363822);
        byte[] plainTextBytes = JsonUtil.obj2String(map).getBytes("UTF-8");

        // 创建加密Cipher
        Cipher cipher = Cipher.getInstance("AES/ECB/NoPadding");
        cipher.init(Cipher.ENCRYPT_MODE, secretKeySpec);

        // 加密数据
        byte[] encryptedBytes = cipher.doFinal(plainTextBytes);

        // 将加密后的数据转换为Base64编码
        String encryptedData = Base64.getEncoder().encodeToString(encryptedBytes);

        // 输出加密后的数据
        System.out.println("加密后的数据 (Base64): " + encryptedData);
        // 输出加密后的数据
        System.out.println("加密后的数据 (Base64): " + encryptedData.length());
    }
    // 填充密钥到32字节
    private static byte[] padKey(byte[] keyBytes) {
        if (keyBytes.length < 32) {
            byte[] paddedKey = new byte[32];
            System.arraycopy(keyBytes, 0, paddedKey, 0, keyBytes.length);
            return paddedKey;
        }
        return keyBytes;
    }
    public static SecretKeySpec getSecretKeySpec(String base64Key) throws Exception {
        byte[] keyBytes = Base64.getDecoder().decode(base64Key); // 解码 Base64 字符串
        return new SecretKeySpec(keyBytes, "AES");
    }

    // 生成 AES 密钥
    public static SecretKey generateKey() throws Exception {
        KeyGenerator keyGenerator = KeyGenerator.getInstance("AES");
        keyGenerator.init(256); // 设置密钥长度为 256 位
        return keyGenerator.generateKey();
    }

    // 加密方法
    public static String encrypt(String plainText, SecretKey secretKey) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, secretKey);
        byte[] encryptedBytes = cipher.doFinal(plainText.getBytes("UTF-8"));
        return Base64.getEncoder().encodeToString(encryptedBytes); // 将加密后的字节数组转为 Base64 字符串
    }

    // 解密方法
    public static String decrypt(String encryptedText, SecretKey secretKey) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, secretKey);
        byte[] encryptedBytes = Base64.getDecoder().decode(encryptedText); // 将 Base64 字符串转回字节数组
        byte[] decryptedBytes = cipher.doFinal(encryptedBytes);
        return new String(decryptedBytes, "UTF-8");
    }

    @Test
    public void testGetGetTimePeriod() {
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

        LocalDateTime startTime4 = LocalDateTime.of(2026, 6, 1, 0, 0, 0);
        int interval4 = 2;
        LocalDateTime current4 = LocalDateTime.now();
        Tuple2<LocalDateTime, LocalDateTime> result4 = getGetTimePeriod(startTime4, interval4, current4);

        System.out.println("开始时间: " + result4.getT1().format(formatter));
        System.out.println("结束时间: " + result4.getT2().format(formatter));
    }

    public Tuple2<LocalDateTime, LocalDateTime> getGetTimePeriod(
            LocalDateTime startTime,
            int monthInterval,
            LocalDateTime currentDate) {

        // 1. 计算从 startTime 到 currentDate 的总完整月数
        long totalMonths = startTime.until(currentDate, ChronoUnit.MONTHS);

        // 2. 当前周期序号（从 0 开始）
        long currentPeriodIndex = totalMonths / monthInterval;

        // 3. 当前周期的开始时间
        LocalDateTime periodStart = startTime.plusMonths(currentPeriodIndex * monthInterval);

        // 4. 当前周期的结束时间（不包含）
        LocalDateTime periodEnd = periodStart.plusMonths(monthInterval);

        return Tuples.of(periodStart, periodEnd);
    }
}
