package com.jd.mallcoo.sms.center.common.utils.encryptHelper;

import java.nio.charset.Charset;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
public class BytesHelper {
    /**
     * bytes 转 hex
     * @param bytes
     * @return
     */
    public static String bytesToHex(byte[] bytes) {
        StringBuilder stringBuilder = new StringBuilder();
        for (byte b : bytes) {
            stringBuilder.append(String.format("%02X", b));
        }
        return stringBuilder.toString();
    }

    public static String StrToHex(String content, String charset){
       var bytes= content.getBytes(Charset.forName(charset));
       return  bytesToHex(bytes);
    }
}
