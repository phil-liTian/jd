package com.jd.mallcoo.cardvoucher.mp.business;

import java.util.regex.Pattern;

/**
 * 字符串业务逻辑
 */
public final class StringBusiness {

    private StringBusiness() {
        // 工具类，禁止实例化
    }

    /**
     * 正则表达式特殊字符转换，防止因为存在特殊字符导致匹配报错
     *
     * @param input 输入字符串
     * @return 转义后的字符串
     */
    public static String escapeSpecialChars(String input) {
        if (input == null || input.trim().isEmpty()) {
            return input;
        }
        return input.replaceAll("[\\-\\[\\]\\/\\{\\}\\(\\)\\*\\+\\?\\.\\\\\\^\\$\\|]", "\\\\$0");
    }
}
