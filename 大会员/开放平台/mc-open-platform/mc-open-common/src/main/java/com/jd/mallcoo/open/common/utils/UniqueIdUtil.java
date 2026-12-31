package com.jd.mallcoo.open.common.utils;

import java.util.UUID;

/**
 * @author zhangzhiheng19
 */
public class UniqueIdUtil {

    /**
     * 生成唯一id
     *
     * @return
     */
    public static String generateUniqueId() {

        return UUID.randomUUID().toString();
    }

    public static void main(String[] args) {

        var uuid = generateUniqueId();
        System.out.println(uuid);
        System.out.println(uuid.length());
    }
}
