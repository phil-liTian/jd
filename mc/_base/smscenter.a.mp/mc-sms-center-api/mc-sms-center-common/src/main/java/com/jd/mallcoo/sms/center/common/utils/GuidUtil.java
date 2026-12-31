package com.jd.mallcoo.sms.center.common.utils;

import java.util.UUID;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
public class GuidUtil {
    /**
     * 获取guid
     * @return
     */
    public static String NewGuid(){
        UUID uuid = UUID.randomUUID();
        String guidString = uuid.toString().replace("-", "");
        return  guidString;
    }
}
