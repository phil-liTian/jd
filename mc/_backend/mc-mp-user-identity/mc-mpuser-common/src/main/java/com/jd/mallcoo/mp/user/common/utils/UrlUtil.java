package com.jd.mallcoo.mp.user.common.utils;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.net.URLEncoder;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 17:39
 */
public class UrlUtil {

    private static final Logger logger = LoggerFactory.getLogger(UrlUtil.class);

    private final static String CHARSET = "UTF-8";

    public static String urlDecode(String value, String charSet) {
        try {
            return URLDecoder.decode(value, charSet);
        } catch (UnsupportedEncodingException e) {
            logger.error("decodeErr", e);
            return null;
        }
    }

    public static String urlEncode(String value, String charSet) {
        try {
            return URLEncoder.encode(value, charSet);
        } catch (UnsupportedEncodingException e) {
            logger.error("encodeErr", e);
            return null;
        }
    }

    public static String urlDecode(String value) {
        return urlDecode(value, CHARSET);
    }

    public static String urlEncode(String value) {
        return urlEncode(value, CHARSET);
    }
}
