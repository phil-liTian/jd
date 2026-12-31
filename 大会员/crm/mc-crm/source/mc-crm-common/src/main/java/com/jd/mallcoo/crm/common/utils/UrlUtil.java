package com.jd.mallcoo.crm.common.utils;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.net.URLEncoder;

/**
 * @author zzc
 */
public class UrlUtil {
    private static final Logger logger = LoggerFactory.getLogger(UrlUtil.class);

    private final static String CHARSET = "UTF-8";

    public static String urlDecode(String value, String charSet) {
        if (value == null) {
            return null;
        }
        try {
            return URLDecoder.decode(value, charSet);
        } catch (UnsupportedEncodingException e) {
            logger.error("decodeErr", e);
            return null;
        }
    }

    public static String urlEncode(String value, String charSet) {
        if (value == null) {
            return null;
        }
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
