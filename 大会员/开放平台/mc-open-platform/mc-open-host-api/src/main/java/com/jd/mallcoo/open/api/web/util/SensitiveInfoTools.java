package com.jd.mallcoo.open.api.web.util;

/**
 * 敏感信息工具类
 */
public class SensitiveInfoTools {

    /**
     * 过滤敏感数据
     *
     * @param isCheckSensitiveInfo 是否启用敏感信息检查
     * @param disableOutput 是否禁止输出
     * @param data 原始数据
     * @return 处理后的数据
     */
    public static String filterData(Boolean isCheckSensitiveInfo, Boolean disableOutput, String data) {
        if (data == null || data.isEmpty()) {
            return data;
        }

        // 如果启用敏感信息检查且禁止输出，则返回脱敏数据
        if (Boolean.TRUE.equals(isCheckSensitiveInfo) && Boolean.TRUE.equals(disableOutput)) {
            return maskData(data);
        }

        return data;
    }

    /**
     * 脱敏手机号
     *
     * @param mobile 手机号
     * @return 脱敏后的手机号
     */
    public static String maskMobile(String mobile) {
        if (mobile == null || mobile.length() < 7) {
            return mobile;
        }
        return mobile.substring(0, 3) + "****" + mobile.substring(mobile.length() - 4);
    }

    /**
     * 脱敏邮箱
     *
     * @param email 邮箱
     * @return 脱敏后的邮箱
     */
    public static String maskEmail(String email) {
        if (email == null || !email.contains("@")) {
            return email;
        }
        int atIndex = email.indexOf("@");
        if (atIndex <= 2) {
            return "***" + email.substring(atIndex);
        }
        return email.substring(0, 2) + "***" + email.substring(atIndex);
    }

    /**
     * 通用数据脱敏
     *
     * @param data 原始数据
     * @return 脱敏后的数据
     */
    private static String maskData(String data) {
        if (data == null || data.length() <= 2) {
            return "***";
        }
        int showLen = Math.min(2, data.length() / 3);
        return data.substring(0, showLen) + "***" + data.substring(data.length() - showLen);
    }
}
