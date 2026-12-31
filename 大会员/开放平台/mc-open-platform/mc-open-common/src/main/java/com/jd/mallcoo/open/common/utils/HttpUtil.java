package com.jd.mallcoo.open.common.utils;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;

public class HttpUtil {

    private static final Logger logger = LoggerFactory.getLogger(HttpUtil.class);

    /**
     * url解码
     */
    public static String urlDecoder(String text) {

        try {
            text = URLDecoder.decode(text, StandardCharsets.UTF_8);
        } catch (Exception e) {
            logger.error("URLDecoder", e);
        }
        return text;
    }

    /**
     * url编码
     */
    public static String urlEncoder(String text) {

        try {
            text = URLEncoder.encode(text, StandardCharsets.UTF_8);
        } catch (Exception e) {
            logger.error("URLEncoder", e);
        }
        return text;
    }
}
