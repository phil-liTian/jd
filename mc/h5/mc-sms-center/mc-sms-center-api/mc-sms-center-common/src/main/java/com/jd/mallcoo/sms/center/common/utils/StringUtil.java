package com.jd.mallcoo.sms.center.common.utils;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
public class StringUtil {
    /**
     * 去掉结尾的
     * @param
     * @return
     */
    public static String TrimEnd(String str,String trimChars){
        String result = str.trim();
        if (result.endsWith(trimChars)) {
            result = result.substring(0, result.length() - 1);
        }
        return result;
    }

    /**
     * 去除多余的空格
     * @param source
     * @return
     */
    public static String appendCompactedString(String source) {
        StringBuilder destination = new StringBuilder();
        boolean previousIsWhiteSpace = false;
        int length = source.length();

        for (int i = 0; i < length; i++) {
            char ch = source.charAt(i);
            if (Character.isWhitespace(ch)) {
                if (previousIsWhiteSpace) {
                    continue;
                }
                destination.append(" ");
                previousIsWhiteSpace = true;
            } else {
                destination.append(ch);
                previousIsWhiteSpace = false;
            }
        }
        return destination.toString();
    }
}
