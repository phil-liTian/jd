package com.jd.mallcoo.common.utils;

import cn.hutool.core.util.NumberUtil;

import java.math.BigDecimal;
import java.math.RoundingMode;

/**
 * Number类型数值比较工具类
 *
 * @author zhangzhiyang
 * @date 2025/03/28
 */
public class BaseNumberUtil extends NumberUtil {

    private BaseNumberUtil() {
    }

    /**
     * 比较一个Number类型的数字是否大于0。
     * 如果传入的数字为null，则认为它小于0。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字大于0，否则返回false
     */
    public static <T extends Number> boolean gtZero(T number) {
        if (number == null) {
            return false;
        }
        return compare(number, 0) > 0;
    }

    /**
     * 比较一个Number类型的数字是否小于0。
     * 如果传入的数字为null，则认为它小于0。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字小于0，否则返回false
     */
    public static <T extends Number> boolean ltZero(T number) {
        if (number == null) {
            return true;
        }
        return compare(number, 0) < 0;
    }

    /**
     * 比较一个Number类型的数字是否等于0。
     * 如果传入的数字为null，则认为它不等于0。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字等于0，否则返回false
     */
    public static <T extends Number> boolean isZero(T number) {
        if (number == null) {
            return false;
        }
        return compare(number, 0) == 0;
    }

    /**
     * 比较一个Number类型的数字是否等于0或者null。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字等于0，否则返回false
     */
    public static <T extends Number> boolean isZeroOrNull(T number) {
        if (number == null) {
            return true;
        }
        return compare(number, 0) == 0;
    }

    /**
     * 比较一个Number类型的数字是否大于或等于0。
     * 如果传入的数字为null，则认为它小于0。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字大于或等于0，否则返回false
     */
    public static <T extends Number> boolean gteZero(T number) {
        if (number == null) {
            return false;
        }
        return compare(number, 0) >= 0;
    }

    /**
     * 比较一个Number类型的数字是否小于或等于0。
     * 如果传入的数字为null，则认为它小于0。
     *
     * @param number 要比较的数字
     * @param <T>    数字类型，必须是Number的子类
     * @return true 如果数字小于或等于0，否则返回false
     */
    public static <T extends Number> boolean lteZero(T number) {
        if (number == null) {
            return true;
        }
        return compare(number, 0) <= 0;
    }


    /**
     * 比较两个Number类型的大小
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return 如果num1 > num2返回1，如果num1 = num2返回0，如果num1 < num2返回-1
     * 如果num1为null且num2不为null，返回-1
     * 如果num1不为null且num2为null，返回1
     * 如果两者都为null，返回0
     */
    public static int compare(Number num1, Number num2) {
        if (num1 == null && num2 == null) {
            return 0;
        }
        if (num1 == null) {
            return -1;
        }
        if (num2 == null) {
            return 1;
        }

        // 转换为BigDecimal进行精确比较
        BigDecimal bd1 = convertToBigDecimal(num1);
        BigDecimal bd2 = convertToBigDecimal(num2);

        return bd1.compareTo(bd2);
    }

    /**
     * 将Number转换为BigDecimal
     *
     * @param number Number类型的数字
     * @return 转换后的BigDecimal
     */
    private static BigDecimal convertToBigDecimal(Number number) {
        if (number instanceof BigDecimal) {
            return (BigDecimal) number;
        } else if (number instanceof Integer || number instanceof Long || number instanceof Short || number instanceof Byte) {
            return new BigDecimal(number.longValue());
        } else if (number instanceof Float || number instanceof Double) {
            return BigDecimal.valueOf(number.doubleValue());
        } else {
            // 其他Number类型的处理
            return new BigDecimal(number.toString());
        }
    }

    /**
     * 判断两个Number类型的数字是否相等。
     * 如果任意一个数字为null，则认为它们不相等。
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @param <T>  数字类型，必须是Number的子类
     * @return true 如果两个数字相等，否则返回false
     */
    public static <T extends Number> boolean eq(T num1, T num2) {
        return compare(num1, num2) == 0;
    }

    /**
     * 判断两个Number类型的数字是否相等。
     * 如果任意一个数字为null，则认为它们不相等。
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @param <T>  数字类型，必须是Number的子类
     * @return true 如果两个数字不相等，否则返回false
     */
    public static <T extends Number> boolean ne(T num1, T num2) {
        return compare(num1, num2) != 0;
    }

    /**
     * 获取两个数字中的较大值
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return 较大的数字，如果两个都是null返回null，如果其中一个为null返回非null的那个
     */
    public static Number max(Number num1, Number num2) {
        if (num1 == null) {
            return num2;
        }
        if (num2 == null) {
            return num1;
        }
        return compare(num1, num2) >= 0 ? num1 : num2;
    }

    /**
     * 获取两个数字中的较小值
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return 较小的数字，如果两个都是null返回null，如果其中一个为null返回非null的那个
     */
    public static Number min(Number num1, Number num2) {
        if (num1 == null) {
            return num2;
        }
        if (num2 == null) {
            return num1;
        }
        return compare(num1, num2) <= 0 ? num1 : num2;
    }


    /**
     * 判断两个数大小，如果num1大于num2则返回true
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return boolean
     */
    public static boolean gt(Number num1, Number num2) {
        return compare(num1, num2) > 0;
    }

    /**
     * 判断两个数大小，如果num1小于num2则返回true
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return boolean
     */
    public static boolean lt(Number num1, Number num2) {
        return compare(num1, num2) < 0;
    }

    /**
     * 判断两个数大小，如果num1小于等于num2则返回true
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return boolean
     */
    public static boolean lte(Number num1, Number num2) {
        return compare(num1, num2) <= 0;
    }

    /**
     * 判断两个数大小，如果num1大于或等于num2则返回true
     *
     * @param num1 第一个数字
     * @param num2 第二个数字
     * @return boolean
     */
    public static boolean gte(Number num1, Number num2) {
        return compare(num1, num2) >= 0;
    }

    /**
     * 保留两位小数，向下取整
     *
     * @param number 数字
     * @return
     */
    public static BigDecimal roundTwoPlaces(BigDecimal number) {
        return NumberUtil.round(number, 2, RoundingMode.DOWN);
    }

}
