package com.jd.mallcoo.custom.common.utils;


import javax.crypto.*;
import javax.crypto.spec.DESKeySpec;
import javax.crypto.spec.IvParameterSpec;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.security.*;
import java.util.Base64;

/**
 * @author: rosun
 * @date: 2022/8/28  13:26
 * @desc: 加密工具
 */

public class DESUtil {

    /**
     * 默认秘钥
     */
    public static String defaultDesKey = "mc$9812k";


    static {
        Security.addProvider(new org.bouncycastle.jce.provider.BouncyCastleProvider());
    }

    private static String MD5SecretKey = "MD5SecretKeyWD";
    /**
     * 偏移变量，固定占8位字节
     */
    private final static String IV_PARAMETER = "98764351";
    /**
     * 密钥算法
     */
    private static final String ALGORITHM = "DES";
    /**
     * 加密/解密算法-工作模式-填充模式
     */
    private static final String CIPHER_ALGORITHM = "DES/CBC/PKCS5Padding";
    /**
     * 默认编码
     */
    private static final String CHARSET_UTF8 = "utf-8";
    private static final String CHARSET_GBK = "gbk";

    /**
     * 生成key
     *
     * @param password
     * @return
     * @throws Exception
     */
    private static Key generateKey(String password) throws Exception {
        DESKeySpec dks = new DESKeySpec(password.getBytes(CHARSET_UTF8));
        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance(ALGORITHM);
        return keyFactory.generateSecret(dks);
    }

    /**
     * DES加密文件
     *
     * @param srcFile  待加密的文件
     * @param destFile 加密后存放的文件路径
     * @return 加密后的文件路径
     */
    public static String encryptFile(String password, String srcFile, String destFile) {
        if (password == null || password.length() < 8) {
            throw new RuntimeException("加密失败，key不能小于8位");
        }
        InputStream is = null;
        OutputStream out = null;
        CipherInputStream cis = null;
        try {
            IvParameterSpec iv = new IvParameterSpec(IV_PARAMETER.getBytes(CHARSET_UTF8));
            Cipher cipher = Cipher.getInstance(CIPHER_ALGORITHM);
            cipher.init(Cipher.ENCRYPT_MODE, generateKey(password), iv);
            is = new FileInputStream(srcFile);
            out = new FileOutputStream(destFile);
            cis = new CipherInputStream(is, cipher);
            byte[] buffer = new byte[1024];
            int r;
            while ((r = cis.read(buffer)) > 0) {
                out.write(buffer, 0, r);
            }
            return destFile;
        } catch (Exception ex) {
            ex.printStackTrace();
        } finally {
            try {
                if (cis != null)
                    cis.close();
                if (is != null)
                    is.close();
                if (out != null)
                    out.close();
            } catch (IOException e) {

            }
        }
        return null;
    }

    /**
     * DES解密文件
     *
     * @param srcFile  已加密的文件
     * @param destFile 解密后存放的文件路径
     * @return 解密后的文件路径
     */
    public static String decryptFile(String password, String srcFile, String destFile) {
        if (password == null || password.length() < 8) {
            throw new RuntimeException("加密失败，key不能小于8位");
        }
        InputStream is = null;
        OutputStream out = null;
        CipherOutputStream cos = null;
        try {
            File file = new File(destFile);
            if (!file.exists()) {
                file.getParentFile().mkdirs();
                file.createNewFile();
            }
            IvParameterSpec iv = new IvParameterSpec(IV_PARAMETER.getBytes(CHARSET_UTF8));
            Cipher cipher = Cipher.getInstance(CIPHER_ALGORITHM);
            cipher.init(Cipher.DECRYPT_MODE, generateKey(password), iv);
            is = new FileInputStream(srcFile);
            out = new FileOutputStream(destFile);
            cos = new CipherOutputStream(out, cipher);
            byte[] buffer = new byte[1024];
            int r;
            while ((r = is.read(buffer)) >= 0) {
                cos.write(buffer, 0, r);
            }
            return destFile;
        } catch (Exception ex) {
            ex.printStackTrace();
        } finally {
            try {
                if (cos != null)
                    cos.close();
                if (is != null)
                    is.close();
                if (out != null)
                    out.close();
            } catch (IOException e) {

            }
        }
        return null;
    }

    public static String encryptByDes(final String souce, String key) throws Exception {
        // DES算法要求有一个可信任的随机数源
        SecureRandom sr = new SecureRandom();
        IvParameterSpec iv = new IvParameterSpec("98764351".getBytes(CHARSET_UTF8));
        byte[] bytes = key.getBytes("UTF-8");
        // 从原始密匙数据创建DESKeySpec对象
        DESKeySpec dks = new DESKeySpec(bytes);
        // 创建一个密匙工厂，然后用它把DESKeySpec转换成 一个SecretKey对象
        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DES");
        SecretKey key1 = keyFactory.generateSecret(dks);
        // Cipher对象实际完成加密操作
        Cipher cipher = Cipher.getInstance("DES/CBC/PKCS7Padding");
        // 用密匙初始化Cipher对象
        cipher.init(Cipher.ENCRYPT_MODE, key1, iv);
        // 现在，获取数据并加密
        byte encryptedData[] = cipher.doFinal(souce.getBytes("UTF-8"));
        // 通过BASE64位编码成字符创形式
        String base64Str = Base64.getEncoder().encodeToString(encryptedData);

        return base64Str;
    }

    public static String decryptByDes(final String souce, final String key) throws Exception {
        // DES算法要求有一个可信任的随机数源
        SecureRandom sr = new SecureRandom();
        String newEncodeStr = souce.replaceAll(" ", "+");
        IvParameterSpec iv = new IvParameterSpec("98764351".getBytes(CHARSET_UTF8));
        // 从原始密匙数据创建DESKeySpec对象
        DESKeySpec dks = new DESKeySpec(key.getBytes("UTF-8"));
        // 创建一个密匙工厂，然后用它把DESKeySpec转换成 一个SecretKey对象
        SecretKeyFactory keyFactory = SecretKeyFactory.getInstance("DES");
        SecretKey key1 = keyFactory.generateSecret(dks);
        // Cipher对象实际完成加密操作
        Cipher cipher = Cipher.getInstance("DES/CBC/PKCS7Padding");
        // 用密匙初始化Cipher对象
        cipher.init(Cipher.DECRYPT_MODE, key1, iv);
        byte[] encryptedData = Base64.getDecoder().decode(newEncodeStr.getBytes());
		/*	// 将加密报文用BASE64算法转化为字节数组
			byte[] encryptedData = Base64.getDecoder().decode(souce.cipher.doFinal(souce.getBytes("UTF-8")));
		*/
        // 用DES算法解密报文
        byte decryptedData[] = cipher.doFinal(encryptedData);
        return new String(decryptedData);
    }

    public static void main(String[] args) throws Exception {
//        String reqStr="{\"cardNo\":\"00000001548574\"}";
//        reqStr=encryptByDes(reqStr,"123dasdwqedw");
//        System.out.println(reqStr);
//        reqStr=new String(Base64.getUrlEncoder().encode(reqStr.getBytes(StandardCharsets.UTF_8)));
//        System.out.println(reqStr);
//        String des = new String(Base64.getUrlDecoder().decode("cS9uUUhYTEJHNkQwUk15dDZZU0ZtS0wrNzVxdkY4QVk1ditxN1ZYZVFHOD0="));
//        System.out.println(decryptByDes(des, "123dasdwqedw"));


        System.out.println(decryptByDes("7iT7cmQCOx5aGY58jezYLYc1sv6GFd9gKh5W/PfQW8JXjh1M1ZRjltzl3XwpsxFvYUcqckON1LY2mJmNNUzUgVzo4ggKpuu+QgevqmIU3tsoGXyAbvwuJSClllmaDENfilo9pMCBDfj+SlWDVF/YtRgQ58JHcaH4XVUGcxS3slOv2T5jpJc3Q7EtyZ5uO9m+sEDA4ABeWS/zo2dBTgwRI0/f/D4nGqdVszWPz+zsqIAhHkvjh9C+OBzBmtgD/8X+NE82hXuF/ShM80TbYsFk5KeovAIamx5dOS6ScQB7OM9yAhgPMt7zgy+euX7G4iu/aHYgbZAMgvtyOZgfuWQD0udjSTo1gzZ90JFxGk1f7Zx+x7xhDzK0DFqZ3QKkB93ELtGSypY/jzsKJ9W5yoLUdozmzp4iDGq++5toiMeQowOZPmEn4V0+dHa//e1+J6vKpYuzJ9rmJ1HrsljEhi9ZZ2Z3cBMSFj4hJIDG9/epQh68+w2ybOblLamj+mphB1oIKQlHj5t2pj4Y2eCll/D00K703eN3tCd1JX8PHjstLBkx3z226255UQlgdJDoGhc0pz0ZX6SLTvpk2h9Ye265TB2Idgn6S5FSFC3HecUqLjRdg2lp6ACtH23iiu+WbFYZiJYTYVGN9z4GoP8+fD+8Z4f5pxTvLCmJ", "123dasdwqedw"));
    }
}

//123dasdwqedw
