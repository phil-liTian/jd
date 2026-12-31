package com.jd.mallcoo.custom.host.open.web;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

public class AESDecryption {
    public static void main(String[] args) {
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
            System.out.println("密钥长度: " + key.length + " 字节");
            System.out.println("密钥: " + Base64.getEncoder().encodeToString(key));

            // 密文（Base64 解码）
            String ciphertextBase64 = "29hsIuv7VFcGspMgE2+6dbSA5FZdvz0JOPf7oV7stp+LbVt/fOjL6i/ZvJbFAKe567RLdN3cG5i1DgNMh41cJA8uytYMO2Xg1qBo2zRizz8=";
            byte[] ciphertext = Base64.getDecoder().decode(ciphertextBase64);
            System.out.println("密文长度: " + ciphertext.length + " 字节");

            // 创建 AES 解密器（ECB模式）
            SecretKeySpec secretKey = new SecretKeySpec(key, "AES");
            Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
            cipher.init(Cipher.DECRYPT_MODE, secretKey);

            // 解密
            byte[] plaintext = cipher.doFinal(ciphertext);
            System.out.println("解密成功！");

            // 输出解密后的明文
            System.out.println("\n解密后的结果:");
            System.out.println(new String(plaintext, StandardCharsets.UTF_8));

            // 输出十六进制表示
            System.out.println("\n十六进制表示:");
            StringBuilder hexString = new StringBuilder();
            for (byte b : plaintext) {
                String hex = Integer.toHexString(0xff & b);
                if (hex.length() == 1) hexString.append('0');
                hexString.append(hex);
            }
            System.out.println(hexString.toString());

        } catch (Exception e) {
            System.out.println("解密失败: " + e.getMessage());
            e.printStackTrace();
        }
    }
}
