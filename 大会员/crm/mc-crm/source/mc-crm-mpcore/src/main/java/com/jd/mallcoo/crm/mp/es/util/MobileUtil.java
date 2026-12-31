package com.jd.mallcoo.crm.mp.es.util;

import cn.hutool.core.util.StrUtil;

/**
 * @author yuanchengman
 * @date 2023-01-11
 */
public class MobileUtil {
    /**
     * 获取手机号，若手机号以‘phone’开头，则返回空字符串；否则返回传入的手机号。
     *
     * @param mobile
     * @return
     */
    public static String getReplaceMobile(String mobile) {
        return StrUtil.startWithIgnoreCase(mobile, "phone") ? "" : mobile;
    }
}
