package com.jd.mallcoo.sms.center.common.utils.encryptHelper;

import org.apache.commons.lang3.StringUtils;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * url编码
 */
public class UrlHelper {
    /**
     * url编码
     * @param value
     * @return
     */
    public static String urlEncode(String value) {
        try {
            return URLEncoder.encode(value, StandardCharsets.UTF_8.toString());
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
            return null;
        }
    }
    public static String urlEncodeToLowerCase(String value) {

        try {
            return urlEncodeToLowerCase(value, StandardCharsets.UTF_8.toString());
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
            return null;
        }
    }

    public static String urlEncodeToLowerCase(String value,String enc) throws UnsupportedEncodingException {

        String encodeStr = URLEncoder.encode(value, enc);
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
     * url编码 加编码格式
     * @param value
     * @param enc
     * @return
     */
    public static String urlEncode(String value,String enc) {
        try {
            return URLEncoder.encode(value, enc);
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
            return null;
        }
    }

    /**
     * url解码
     * @param value
     * @return
     */
    public static String urlDecode(String value) {
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8.toString());
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
            return null;
        }
    }

    /**
     * 解码
     * @param value
     * @param enc
     * @return
     */
    public static  String urlDecode(String value,String enc) {
        try {
            return URLDecoder.decode(value, enc);
        } catch (UnsupportedEncodingException e) {
            e.printStackTrace();
            return null;
        }
    }
}
