package com.jd.mallcoo.custom.common.utils;

import cn.hutool.core.util.StrUtil;
import org.apache.commons.lang3.StringUtils;

import java.text.DecimalFormat;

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
     * 字符串（用户名） 脱敏
     * @return
     */
    public static String nameDesensitization(String value){

        if(StringUtils.isNotBlank(value)) {
            if(StringUtils.length(value) >= 3){
                return StringUtils.left(value, 1).concat(StringUtils.removeStart(StringUtils.leftPad(StringUtils.right(value, 1), StringUtils.length(value), "*"), "***"));
            }
            if(StringUtils.length(value) == 2){
                String name = StringUtils.left(value, 1);
                return StringUtils.rightPad(name,StringUtils.length(value),"*");
            }
            return "*";
        }
        return value;
    }

    /**
     * 字符串（用户名） 脱敏 保留原字符长度
     * @return
     */
    public static String maskUserName(String userName) {
        if (userName == null || userName.isEmpty()) {
            return userName;
        }
        int length = userName.length();
        if (length <= 2) {
            return userName.charAt(0) + "*";
        } else {
            int maskLength = length - 2;
            StringBuilder sb = new StringBuilder();
            sb.append(userName.charAt(0));
            for (int i = 0; i < maskLength; i++) {
                sb.append("*");
            }
            sb.append(userName.charAt(length - 1));
            return sb.toString();
        }
    }

    /**
     * 证件号脱敏 保留长度，保留前二后三
     * @param str
     * @return
     */
    public static String maskCardNo(String str) {
        if (str == null || str.isEmpty()) {
            return str;
        }
        int length = str.length();
        if (length <= 5) {
            return str;
        } else {
            int maskLength = length - 5;
            StringBuilder sb = new StringBuilder();
            sb.append(str.substring(0, 2));
            for (int i = 0; i < maskLength; i++) {
                sb.append("*");
            }
            sb.append(str.substring(length - 3));
            return sb.toString();
        }
    }

    /**
     * 手机号号脱敏 保留长度，保留前三后四
     * @param str
     * @return
     */
    public static String maskMobile(String str) {
        if (str == null || str.isEmpty()) {
            return str;
        }
        int length = str.length();
        if (length <= 7) {
            return str;
        } else {
            int maskLength = length - 7;
            StringBuilder sb = new StringBuilder();
            sb.append(str.substring(0, 3));
            for (int i = 0; i < maskLength; i++) {
                sb.append("*");
            }
            sb.append(str.substring(length - 4));
            return sb.toString();
        }
    }



    /**
 * 格式化金额
 * @param amount 金额
 * @return 格式化后的金额字符串 至多保留两位小数
 */
public static String formatMoney(double amount) {
        // 如果金额是整数，则不保留小数位
        if (amount == (long) amount) {
            return String.format("%d", (long)amount);
        } else {
            // 不是整数，保留至多两位小数
            DecimalFormat formatter = new DecimalFormat("0.00");
            return formatter.format(amount);
        }
    }

    public static String getLastTwoChar(long number) {
        // 将long类型的数值转换为字符串
        String numberStr = Long.toString(number);
        // 取得字符串的最后两位
        String lastTwo = numberStr.substring(numberStr.length() - 2);
        // 如果不足两位，在前面补零
        if (lastTwo.length() < 2) {
            return String.format("%02d", Integer.parseInt(lastTwo));
        } else {
            return lastTwo;
        }
    }

}
