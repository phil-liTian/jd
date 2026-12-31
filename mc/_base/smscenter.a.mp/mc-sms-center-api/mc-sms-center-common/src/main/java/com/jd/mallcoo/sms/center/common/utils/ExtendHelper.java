package com.jd.mallcoo.sms.center.common.utils;


import org.apache.commons.codec.binary.Hex;
import org.apache.commons.lang3.StringUtils;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.Charset;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.Base64;
import java.util.Locale;


/**
 * @author lxq
 * @date 2023-05-23
 */
public class ExtendHelper {
    /**
     * 判断手机号是国内还是国际
     *
     * @param mobile
     * @return
     */
    public static int IsInternationalMobile(String mobile) {
        if (StringUtils.isEmpty(mobile)) {
            return 0;
        }
        if (mobile.contains("-")) {
            return 1;
        }
        return 0;
    }

    //region MD5加密

    /**
     * MD5加密大写
     *
     * @param source
     * @return
     * @throws NoSuchAlgorithmException
     */
    public static String StrToMd5All(String source) throws NoSuchAlgorithmException {
        return MD5Encrypt(source, 32).toUpperCase();
    }

    /**
     * MD5加密
     *
     * @param source
     * @param length
     * @return
     * @throws NoSuchAlgorithmException
     */
    public static String MD5Encrypt(String source, int length) throws NoSuchAlgorithmException {
        String result = "";//通过result返回结果值
        MessageDigest md = MessageDigest.getInstance("MD5");
        md.update(source.getBytes());//2.传入需要计算的字符串更新摘要信息，传入的为字节数组byte[],将字符串转换为字节数组使用getBytes()方法完成
        byte b[] = md.digest();//3.计算信息摘要digest()方法,返回值为字节数组
        int i;//定义整型
        //声明StringBuffer对象
        StringBuffer buf = new StringBuffer("");
        for (int offset = 0; offset < b.length; offset++) {
            i = b[offset];//将首个元素赋值给i
            if (i < 0)
                i += 256;
            if (i < 16)
                buf.append("0");//前面补0
            buf.append(Integer.toHexString(i));//转换成16进制编码
        }
        switch (length) {
            case 16://16位密文是32位密文的9到24位字符
                return buf.toString().substring(8, 24);
            case 32:
                return buf.toString().substring(0, 32);
            default:
                return buf.toString();
        }
    }
    //endregion
    //region base64

    /**
     * Base64
     *
     * @return
     */
    public static String Base64Encode(String source) throws UnsupportedEncodingException {
        return Base64Encode(source, Charset.forName("utf-8"));
    }

    /**
     * Base64
     *
     * @return
     */
    public static String Base64Encode(String source, Charset charset) throws UnsupportedEncodingException {
        return Base64.getEncoder().encodeToString(source.getBytes(charset));
    }

    //endregion
    //region 对应C#中HttpUtility.UrlEncode和UrlDeCode（字母小写）
    public static String getEncode(String needEncodeStr) throws UnsupportedEncodingException {
        return getEncode(needEncodeStr, Charset.forName("utf-8"));
    }

    /**
     * url编码
     * url编码函数加密后的值，% 后面的字母转为小写
     *
     * @param needEncodeStr
     * @return
     * @throws UnsupportedEncodingException
     */
    public static String getEncode(String needEncodeStr, Charset charset) throws UnsupportedEncodingException {
        String encodeStr = URLEncoder.encode(needEncodeStr, charset);
        String[] uppercase = new String[0XFF + 1];
        String[] lowercase = new String[0XFF + 1];
        for (int i = 0; i <= 0XFF; i++) {
            uppercase[i] = "%" + String.format("%02x", i);
            lowercase[i] = uppercase[i];
            uppercase[i] = uppercase[i].toUpperCase();
        }
        return StringUtils.replaceEach(encodeStr, uppercase, lowercase);
    }

    /**
     * 将%后面的小写字母重新转换回大写，再进行解密
     *
     * @param encodeStr
     * @return
     * @throws UnsupportedEncodingException
     */
    public static String getDecode(String encodeStr, Charset charset) throws UnsupportedEncodingException {
        String[] uppercase = new String[0XFF + 1];
        String[] lowercase = new String[0XFF + 1];
        for (int i = 0; i <= 0XFF; i++) {
            uppercase[i] = "%" + String.format("%02x", i);
            lowercase[i] = uppercase[i];
            uppercase[i] = uppercase[i].toUpperCase();
        }
        String s = StringUtils.replaceEach(encodeStr, lowercase, uppercase);
        return URLDecoder.decode(s, charset);
    }
    //endregion

    //region 时间戳

    /**
     * 秒级别
     *
     * @param time
     * @return
     */
    public static String ToTimestamp(LocalDateTime time) {
        return String.valueOf(time.toEpochSecond(ZoneOffset.ofHours(8)));
    }

    /**
     * 秒级别
     *
     * @param time
     * @return
     */
    public static Long  ToTimestampByLong(LocalDateTime time) {
        return time.toEpochSecond(ZoneOffset.ofHours(8));
    }

    /**
     * 毫秒级别
     *
     * @param time
     * @return
     */
    public static String ToTimestampMs(LocalDateTime time) {
        return String.valueOf(time.toInstant(ZoneOffset.ofHours(8)).toEpochMilli());
    }

    //endregion

    //region hex编码

    /**
     * hex编码小写
     * utf-8编码
     * @param content
     * @return
     */
    public static String strToHex(String content) {
        return  strToHex(content,Charset.forName("utf-8"));
    }
    /**
     * hex编码小写
     * @param content
     * @param charset
     * @return
     */
    public static String strToHex(String content,Charset charset) {
        var bytes=content.getBytes(charset);
        return Hex.encodeHexString(bytes);
    }

    //endregion

    //region sha256
    /**
     * sha256
     *
     * @param plaintext 明文
     * @return {@link String}
     */
    public static String sha256(String plaintext,String secret) {
        try {
            System.out.println("需要加密的参数为：" + plaintext);
            Mac sha256 = Mac.getInstance("HmacSHA256");
            SecretKeySpec secretKey = new SecretKeySpec(secret.getBytes(), "HmacSHA256");
            sha256.init(secretKey);
            byte[] bytes = sha256.doFinal(plaintext.getBytes());
            String sign = byte2String(bytes);
            System.out.println("签名为：" + sign);
            return sign;
        } catch (Exception e) {
            e.printStackTrace();
        }
        return null;
    }
    /**
     * byte转string
     *
     * @param bytes 字节
     * @return {@link String}
     */
    private static String byte2String(byte[] bytes) {
        StringBuilder sb = new StringBuilder();
        for (byte b : bytes) {
            int v = b & 0xFF;
            String hv = Integer.toHexString(v).toLowerCase(Locale.CHINA);
            if (hv.length() < 2) {
                sb.append(0);
            }
            sb.append(hv);
        }
        return sb.toString();
    }
    //endregion

    //region
    public static String hashEncryptBase64(String algorithm, String input, String encoding) throws NoSuchAlgorithmException, UnsupportedEncodingException {
        MessageDigest digest = MessageDigest.getInstance(algorithm);
        byte[] data = digest.digest(input.getBytes(encoding));

        return Base64.getEncoder().encodeToString(data);
    }
    //endregion

    //region
    public static  byte[] ToMd532ToByte(String s,String encoder) throws NoSuchAlgorithmException {
        Charset charset = Charset.forName(encoder);
        MessageDigest md5;
        md5 = MessageDigest.getInstance("MD5");
        byte[] bytes = md5.digest(s.getBytes(charset));
        return  bytes;
    }
    //endregion
}
