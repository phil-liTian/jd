package com.jd.mallcoo.mp.user.common;

import java.util.UUID;

/**
 * ID工具类，生成各种格式的id
 *
 * @author damon
 * @date 2020-08-17
 */
public class IDHelper {
    /**
     * 生成32位uuid（去掉了'-'）
     *
     * @return
     */
    public static String buildUUId32() {
        UUID uuid = UUID.randomUUID();
        return uuid.toString().replace("-", "");
    }
}
