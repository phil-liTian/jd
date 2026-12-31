package com.jd.mallcoo.mp.common.utils;

/**
 * 商场工具类
 * 对应 .NET: Mc.Mall.SharedRepository.Common
 *
 * @author mallcoo
 */
public class MallUtils {

    /**
     * 是否标准版商场
     * 对应 .NET: Common.IsSPMall
     *
     * @param mallID 商场ID
     * @return 是否标准版商场
     */
    public static boolean isSPMall(Long mallID) {
        return mallID != null && mallID >= 10000;
    }

    /**
     * 是否标准版商户
     * 对应 .NET: Common.IsSPShop
     *
     * @param shopID 商户ID
     * @return 是否标准版商户
     */
    public static boolean isSPShop(Long shopID) {
        return shopID != null && shopID >= 500000;
    }

    /**
     * 判断字符串是否为手机号码格式
     *
     * @param mobile 手机号
     * @return 是否为手机号
     */
    public static boolean isMobile(String mobile) {
        if (mobile == null || mobile.isEmpty()) {
            return false;
        }
        String mobilePattern = "^[1-9][0-9]{10}$";
        return mobile.matches(mobilePattern);
    }

    /**
     * 生成随机数字
     *
     * @param length 长度
     * @return 随机数字字符串
     */
    public static String generateRandomNum(int length) {
        char[] pattern = new char[]{'0', '1', '2', '3', '4', '5', '6', '7', '8', '9'};
        StringBuilder result = new StringBuilder();
        int n = pattern.length;
        java.util.Random random = new java.util.Random();
        for (int i = 0; i < length; i++) {
            int rnd = random.nextInt(n);
            result.append(pattern[rnd]);
        }
        return result.toString();
    }

    /**
     * 生成随机字符串
     *
     * @param length 长度
     * @return 随机字符串
     */
    public static String generateRandomString(int length) {
        char[] pattern = new char[]{
                '2', '3', '4', '5', '6', '7', '8', '9',
                'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'm', 'n', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
        };
        StringBuilder result = new StringBuilder();
        int n = pattern.length;
        java.util.Random random = new java.util.Random();
        for (int i = 0; i < length; i++) {
            int rnd = random.nextInt(n);
            result.append(pattern[rnd]);
        }
        return result.toString();
    }
}
