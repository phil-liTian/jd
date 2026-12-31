package com.jd.mallcoo.custom.common.utils.laike.crypt;

import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.io.ByteArrayOutputStream;
import java.util.Base64;
import java.util.Random;
import java.util.zip.Deflater;

/**
 * @author : penghaiqing3
 * @date : 2024/4/7 11:55
 * @desc : 来客aes加解密
 */
public class AesUtil {

    public static String encryptData(String data, String key) {
        return encrypt(data, key.getBytes());
    }

    // 加密
    private static String encrypt(String data, byte[] aesKey) { // 压缩--> AES --> base64
        try {
            if (data.length() > 0) {
                byte[] compressByte = compress(data.getBytes()); // 压缩
                if (compressByte != null) {
                    String randomIv = createRandomIv(16);
                    byte[] iv = randomIv.getBytes();
                    byte[] aesByte = encodeAES(compressByte, aesKey, iv); // AES加密
                    if (aesByte != null) {
                        byte[] newData = byteArrayMerger(iv, aesByte);
                        if (newData != null) {
                            return new String(Base64.getEncoder().encode(newData)).trim(); // base64加密
                        }
                    }
                }
            }
        } catch (Exception e) {
        }
        return "";
    }

    private static byte[] encodeAES(byte[] encData, byte[] secretKey, byte[] vector) {
        return generateAESCBCAlgorithm(Cipher.ENCRYPT_MODE, encData, secretKey, vector);
    }

    private static byte[] byteArrayMerger(byte[] srcByte1, byte[] srcByte2) {
        byte[] targetByte = null;
        if (srcByte1 != null && srcByte2 != null) {
            targetByte = new byte[srcByte1.length + srcByte2.length];
            System.arraycopy(srcByte1, 0, targetByte, 0, srcByte1.length);
            System.arraycopy(srcByte2, 0, targetByte, srcByte1.length, srcByte2.length);
        }

        return targetByte;
    }

    private static byte[] generateAESCBCAlgorithm(int opMode, byte[] encData, byte[] secretKey, byte[] vector) {
        if (encData != null && secretKey != null && vector != null) {
            try {
                SecretKeySpec keySpec = new SecretKeySpec(secretKey, "AES");
                Cipher cipher = Cipher.getInstance("AES/CBC/PKCS5Padding");
                IvParameterSpec iv = new IvParameterSpec(vector);
                cipher.init(opMode, keySpec, iv);
                return cipher.doFinal(encData);
            } catch (Throwable e) {
                e.printStackTrace();
            }
        }

        return null;
    }


    private static String createRandomIv(int length) {
        StringBuilder sb = new StringBuilder();
        Random random = new Random();
        int data = 0;
        for (int i = 0; i < length; i++) {
            data = random.nextInt(10); // 仅仅会生成0~9
            sb.append(data);
        }

        return sb.toString();
    }


    // 压缩base64内容
    private static byte[] compress(byte[] data) {
        byte[] output = null;
        if (data != null && data.length > 0) {
            Deflater def= new Deflater();
            def.setLevel(9);
            def.setInput(data);
            def.finish();

            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
            try {
                byte[] buf = new byte[8 * 1024];
                while (!def.finished()) {
                    int byteCount = def.deflate(buf);
                    byteArrayOutputStream.write(buf, 0, byteCount);
                }
                output = byteArrayOutputStream.toByteArray();
            } catch (Exception e) {
                e.printStackTrace();
            } finally {
                try {
                    byteArrayOutputStream.close();
                } catch (Exception e) {
                    e.printStackTrace();
                }
            }

            def.end();
        }
        return output;
    }



}
