package com.jd.mallcoo.tuan.common.utils;

import cn.hutool.core.util.DesensitizedUtil;

public class DesensitizationUtil {

    public static String desensitized(String str, DesensitizedUtil.DesensitizedType type, boolean isReplace) {
        if (isReplace) {
            return DesensitizedUtil.desensitized(str, type);
        }
        return str;
    }
}
