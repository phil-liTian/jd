package com.jd.mallcoo.sms.center.common.comparator;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
public class StringComparator  implements java.util.Comparator<String> {
    @Override
    public int compare(String s1, String s2) {
        return s1.compareTo(s2);
    }
}
