package com.jd.paas.custom.common.utils;

import cn.hutool.core.util.StrUtil;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * @author mallcoo
 */
public class MyStrUtil {

    /**
     * 字符串相似度，数字越大，相似度越小。
     *
     * @param source 源字符串
     * @param target 目标字符串
     * @return
     */
    public static int editDistance(String source, String target) {
        char[] sources = source.toCharArray();
        char[] targets = target.toCharArray();
        int sourceLen = sources.length;
        int targetLen = targets.length;
        int[][] d = new int[sourceLen + 1][targetLen + 1];

        for (int i = 0; i <= sourceLen; i++) {
            d[i][0] = i;
        }

        for (int i = 0; i <= targetLen; i++) {
            d[0][i] = i;
        }

        for (int i = 1; i <= sourceLen; i++) {
            for (int j = 1; j <= targetLen; j++) {
                if (sources[i - 1] == targets[j - 1]) {
                    d[i][j] = d[i - 1][j - 1];
                } else {
                    //插入
                    int insert = d[i][j - 1] + 1;
                    //删除
                    int delete = d[i - 1][j] + 1;
                    //替换
                    int replace = d[i - 1][j - 1] + 1;

                    d[i][j] = Math.min(insert, delete) > Math.min(delete, replace) ? Math.min(delete, replace) :
                            Math.min(insert, delete);
                }
            }
        }

        return d[sourceLen][targetLen];
    }

    /**
     * 首字母转大写
     *
     * @param s
     * @return
     */
    public static String toUpperCaseFirstOne(String s) {
        if (StrUtil.isEmpty(s)) {
            return s;
        }
        if (Character.isUpperCase(s.charAt(0))) {
            return s;
        } else {
            return (new StringBuilder()).append(Character.toUpperCase(s.charAt(0))).append(s.substring(1)).toString();
        }
    }

    /**
     * 首字母转小写
     *
     * @param s
     * @return
     */
    public static String toLowerCaseFirstOne(String s) {
        if (StrUtil.isEmpty(s)) {
            return s;
        }
        if (Character.isLowerCase(s.charAt(0))) {
            return s;
        } else {
            return (new StringBuilder()).append(Character.toLowerCase(s.charAt(0))).append(s.substring(1)).toString();
        }
    }

    /**
     * MD5加密示例
     */
    public static String getOpenAPIMD5(String signStr) {

        try {
            MessageDigest md5Instance = MessageDigest.getInstance("MD5");
            md5Instance.update(signStr.getBytes(StandardCharsets.UTF_8));
            byte[] source = md5Instance.digest();

            char[] hexDigits = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};
            int j = source.length;
            char[] str = new char[j * 2];
            int k = 0;
            for (byte byte0 : source) {
                str[k++] = hexDigits[byte0 >>> 4 & 0xf];
                str[k++] = hexDigits[byte0 & 0xf];
            }

            return new String(str).substring(8, 24);
        } catch (NoSuchAlgorithmException e) {
            return "";
        }
    }

    public static BigDecimal getAmount(double amount) {
        return BigDecimal.valueOf(amount)
                .setScale(2, RoundingMode.HALF_UP)
                .stripTrailingZeros();
    }

    /**
     * 字符串脱敏处理
     * 如果只有两个字的最后一个字变为*
     * 二个字以上的仅保留首尾两个字，其他中间的都变为*
     * 如果为空则为空字符串
     *
     * @param str 需要处理的字符串
     * @return 脱敏后的字符串
     */
    public static String maskName(String str) {
        if (StrUtil.isEmpty(str)) {
            return "";
        }
        
        int length = str.length();
        if (length == 2) {
            // 如果只有两个字，最后一个字变为*
            return str.charAt(0) + "*";
        } else if (length > 2) {
            // 如果超过两个字，保留首尾两个字，中间的都变为*
            StringBuilder result = new StringBuilder();
            result.append(str.charAt(0));
            
            // 添加中间的星号
            for (int i = 0; i < length - 2; i++) {
                result.append("*");
            }
            
            // 添加最后一个字
            result.append(str.charAt(length - 1));
            
            return result.toString();
        }
        
        // 如果只有一个字符，直接返回原字符串
        return str;
    }

}
