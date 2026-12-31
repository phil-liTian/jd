package com.jd.mallcoo.open.common.utils;

import org.springframework.util.Base64Utils;

import java.util.UUID;

/**
 * ID工具类，生成各种格式的id
 *
 * @author xingyuyang
 * @date 20210804
 */
public class IDHelper {

    /**
     * 生成32位uuid（去掉了'-'）
     */
    public static String getUUID32() {
        UUID uuid = UUID.randomUUID();
        return uuid.toString().replace("-", "");
    }

    /**
     * 生成16位uuid（去掉了'-'）
     */
    public static String getUUID16() {
        UUID uuid = UUID.randomUUID();
        return uuid.toString().replace("-", "").substring(8, 24);
    }

    /**
     * 取得6位的GUID
     * Convert.ToBase64String(Guid.NewGuid().ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-").Substring(0, 6);
     *
     * @return
     */
    public static String getBy6() {

        String uuid = UUID.randomUUID().toString();
        return Base64Utils.encodeToString(uuid.getBytes()).substring(0, 6);
    }

    /**
     * 取得16位的GUID
     * long i = 1;
     * foreach (byte b in Guid.NewGuid().ToByteArray())
     * {
     * i *= ((int)b + 1);
     * }
     * return string.Format("{0:x}", i - DateTime.Now.Ticks);
     *
     * @return
     */
    public static String getBy16() {

        long num = 1;
        var bytes = UUID.randomUUID().toString().getBytes();
        for (byte b : bytes) {
            num *= ((int) b + 1);
        }
        var result = Long.toHexString(num - System.currentTimeMillis());
        if (result.length() != 16) {
            return getBy16();
        }

        return result;
    }

}
