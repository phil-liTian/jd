package com.jd.mallcoo.cardvoucher.common.utils;

import java.nio.ByteBuffer;
import java.util.Base64;
import java.util.UUID;

public class GUDIHelper {

    /**
     * 取得6位的GUID
     */
    public static String getBy6() {
        return convertToBase64().substring(0, 6);
    }

    /**
     * 取得16位的GUID
     */
    public static String getBy16() {
        long num = 1L;
        byte[] array = getUuidBytes();
        for (byte b : array) {
            num *= (b + 1);
        }
        return Long.toHexString(num - System.currentTimeMillis());
    }

    /**
     * 取得至多22位的GUID，大于22则返回16位
     *
     * @param length GUID长度
     */
    public static String getByLength(int length) {
        if (length > 0 && length <= 22) {
            return convertToBase64().substring(0, length);
        }
        return convertToBase64().substring(0, 16);
    }

    /**
     * 取得22位的GUID
     */
    public static String getBy22() {
        return convertToBase64();
    }

    /**
     * 取得32位的GUID
     */
    public static String getBy32() {
        return UUID.randomUUID().toString().replace("-", "");
    }

    /**
     * 辅助方法：将UUID转换为Base64编码字符串
     */
    private static String convertToBase64() {
        byte[] bytes = getUuidBytes();
        String base64 = Base64.getUrlEncoder().withoutPadding().encodeToString(bytes);
        return base64.replace("+", "-").replace("_", "/");
    }

    /**
     * 辅助方法：获取UUID的字节数组
     */
    private static byte[] getUuidBytes() {
        UUID uuid = UUID.randomUUID();
        ByteBuffer bb = ByteBuffer.wrap(new byte[16]);
        bb.putLong(uuid.getMostSignificantBits());
        bb.putLong(uuid.getLeastSignificantBits());
        return bb.array();
    }
}
