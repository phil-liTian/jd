package com.jd.mallcoo.sms.center.common.utils;

import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * 短信日志脱敏工具
 *
 * @author mallcoo
 */
public class SmsMaskUtil {
    /**
     * 脱敏掩码字符
     */
    private static final char MASK_CHAR = '*';

    /**
     * 验证码关键字：验证码、校验码、动态码、code。
     * code 前加词边界，避免把 subcode、qrcode 等当成关键字
     */
    private static final String KEYWORD_REGEX = "(?:验证码|校验码|动态码|\\bcode)";

    /**
     * 关键字与验证码之间允许出现的分隔符：是、为、is、半角/全角冒号、空白（含全角空格），
     * 可缺省、可重复、不限先后顺序
     */
    private static final String SEPARATOR_REGEX = "(?:[是为:：\\s\\u3000]|is){0,6}";

    /**
     * 验证码脱敏匹配规则：必须带“验证码/校验码/动态码/code”等关键字前缀，关键字与数字之间
     * 允许出现“是/为/is”、中英文冒号以及空白字符（均可缺省），可匹配如下格式：
     * 您的验证码3455 / 您的验证码666666（关键字后直接跟数字）
     * 您的验证码是3455 / 您的验证码是:3455 / 您的验证码是：3455
     * 您的验证码是345588 / 您的验证码是:345588 / 您的验证码是：345588
     * 验证码值只处理四位和六位数字，且其后不能再紧跟数字，
     * 避免把手机号、订单号等无关数字串误脱敏
     */
    private static final Pattern VERIFY_CODE_PATTERN = Pattern.compile(
            KEYWORD_REGEX + SEPARATOR_REGEX + "(\\d{6}|\\d{4})(?!\\d)",
            Pattern.CASE_INSENSITIVE);

    private SmsMaskUtil() {
    }

    /**
     * 对短信内容中“您的验证码是3455”格式的验证码脱敏，四位替换成 ****，六位替换成 ******
     * <p>
     * 只处理明文短信内容，内容被 url 编码、GBK 编码、Base64 等方式编码后识别不到关键字，不做处理。
     *
     * @param text 第三方请求体/消息内容
     * @return 脱敏后的文本，入参为空时原样返回
     */
    public static String maskVerifyCode(String text) {
        if (text == null || text.isEmpty()) {
            return text;
        }
        Matcher matcher = VERIFY_CODE_PATTERN.matcher(text);
        char[] chars = null;
        while (matcher.find()) {
            if (chars == null) {
                chars = text.toCharArray();
            }
            for (int i = matcher.start(1); i < matcher.end(1); i++) {
                chars[i] = MASK_CHAR;
            }
        }
        return chars == null ? text : new String(chars);
    }
}
