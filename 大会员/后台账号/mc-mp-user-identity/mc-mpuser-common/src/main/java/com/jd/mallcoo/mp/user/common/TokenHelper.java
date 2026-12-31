package com.jd.mallcoo.mp.user.common;

import java.io.IOException;
import java.util.Base64;
import java.util.UUID;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/1 19:27
 */
public class TokenHelper {

    /**
     * 生成 token
     *
     * @return
     * @throws IOException
     */
    public static String buildToken() {
        String token1 = buildTempToken();
        String token2 = buildTempToken();

        String token = (token1 + token2).substring(0, 32);
        return token;
    }

    /**
     * 生成 token
     *
     * @return
     */
    private static String buildTempToken() {
        UUID uuid = UUID.randomUUID();
        uuid.toString().getBytes();
        String s = Base64.getEncoder().encodeToString(uuid.toString().getBytes());
        String token = trimEnd(s, '=')
                .replace('/', '_')
                .replace('+', '-');
        return token;
    }

    /**
     * 从字符串末尾移除指定字符，直到遇到其他字符停止移除操作
     *
     * @param s        要处理的字符串
     * @param trimChar 要从末尾移除的字符
     * @return
     */
    private static String trimEnd(String s, char trimChar) {
        char[] chars = s.toCharArray();

        int start = 0;
        int end = chars.length - 1;
        for (; end >= start; --end) {
            char ch = chars[end];
            if (trimChar != ch) {
                break;
            }
        }

        return s.substring(start, end);
    }
}
