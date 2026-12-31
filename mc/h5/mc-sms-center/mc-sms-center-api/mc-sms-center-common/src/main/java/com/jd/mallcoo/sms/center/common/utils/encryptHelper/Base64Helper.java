package com.jd.mallcoo.sms.center.common.utils.encryptHelper;

import java.io.UnsupportedEncodingException;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
public class Base64Helper {

    /**
     * Base64
     *
     * @return
     */
    public static String Base64Encode(String source) throws UnsupportedEncodingException {
        return Base64Encode(source, StandardCharsets.UTF_8);
    }

    /**
     * Base64
     *
     * @return
     */
    public static String Base64Encode(String source, Charset charset) throws UnsupportedEncodingException {
        return Base64.getEncoder().encodeToString(source.getBytes(charset));
    }
}
