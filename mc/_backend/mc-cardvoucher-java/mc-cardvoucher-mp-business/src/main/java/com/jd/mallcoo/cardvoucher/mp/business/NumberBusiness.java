package com.jd.mallcoo.cardvoucher.mp.business;

/**
 * 数字帮助类
 */
public final class NumberBusiness {

    private NumberBusiness() {
        // 工具类，禁止实例化
    }

    /**
     * double类型的小数位数检查
     *
     * @param num    double类型数字
     * @param digits 限制小数位数（大于）
     * @return 是否符合要求
     */
    public static boolean decimalDigitsCheck(double num, int digits) {
        String[] insteadMoneyArray = String.valueOf(num).split("\\.");
        // 有小数，并且小数位数超过限制
        if (insteadMoneyArray.length == 2 && insteadMoneyArray[1].length() > digits) {
            return false;
        }
        return true;
    }

    /**
     * double类型的小数位数检查（默认2位小数）
     *
     * @param num double类型数字
     * @return 是否符合要求
     */
    public static boolean decimalDigitsCheck(double num) {
        return decimalDigitsCheck(num, 2);
    }

    /**
     * 用户手机号加 *
     *
     * @param mobile                   手机号
     * @param haveSensitiveDataExport  是否拥有导出敏感数据的权限（true：拥有权限）
     * @param coverCount               加星号位数
     * @return 脱敏后的手机号
     */
    public static String mobileCoverup(String mobile, boolean haveSensitiveDataExport, int coverCount) {
        // 没有手机号 或 拥有导出敏感数据的权限 或 手机号长度不够，则无需处理
        if (mobile == null || mobile.trim().isEmpty() || haveSensitiveDataExport || mobile.length() <= coverCount) {
            return mobile;
        }

        int endIndex = mobile.length() - coverCount;
        String mobileStart = mobile.substring(0, endIndex);
        mobile = mobileStart + "*".repeat(coverCount);

        return mobile;
    }

    /**
     * 用户手机号加 *（默认4位）
     *
     * @param mobile                   手机号
     * @param haveSensitiveDataExport  是否拥有导出敏感数据的权限（true：拥有权限）
     * @return 脱敏后的手机号
     */
    public static String mobileCoverup(String mobile, boolean haveSensitiveDataExport) {
        return mobileCoverup(mobile, haveSensitiveDataExport, 4);
    }
}
