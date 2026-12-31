package com.jd.mallcoo.custom.common.utils;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 17:25
 * @desc : 缓存key
 */
public class RedisKeyHelper {

    /**
     * 缓存key间隔符号
     */
    private static final String SPLIT_SYMBOL_COlON = ":";

    /**
     * 按照业务添加的前缀
     */
    private static final String SuNingPrexKey = "SuNing";

    /**
     * 按照业务添加的前缀
     */
    public static final String XingHePrexKey = "XingHe";

    public static String getTradeRecordKey(long mallId, String orderNo) {
        return SuNingPrexKey + SPLIT_SYMBOL_COlON + mallId + SPLIT_SYMBOL_COlON + orderNo;
    }

    public static String getKey(String prex,String... keys) {
        String key = String.join(SPLIT_SYMBOL_COlON, keys);
        return prex + SPLIT_SYMBOL_COlON + key;
    }

}
