package com.jd.mallcoo.common.business;

/**
 * 手机号处理类
 */
public class MobileBusiness {

    /**
     * 获取国际手机号区号
     *
     * @param mobile 手机号
     * @return 区号
     */
    public static String getInternationalMobileCode(String mobile) {
        if (mobile == null || mobile.trim().isEmpty()) {
            return "";
        }
        if (!mobile.contains("-")) {
            return "";
        }
        try {
            return mobile.split("-")[0];
        } catch (Exception e) {
            return "";
        }
    }

    /**
     * 获取国际手机号
     *
     * @param code 区号
     * @param mobile 手机号
     * @return 国际手机号
     */
    public static String getInternationalMobile(String code, String mobile) {
        if (code == null || code.trim().isEmpty()) {
            return mobile;
        }
        if (code.equals("86")) {
            return mobile;
        }
        return code + '-' + mobile;
    }
}
