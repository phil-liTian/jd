package com.jd.mallcoo.custom.common.utils;

import com.jd.mallcoo.custom.common.enums.PurchaseStatisticsBusinessEnum;

/**
 * @author : penghaiqing3
 * @date : 2025年10月11日
 * @desc : 业务key生成工具类
 */
public class BusinessStatsKeyHelper {

    /**
     * key间隔符号
     */
    private static final String SPLIT_SYMBOL_COlON = "-";

    /**
     * Vic预约免费额度key
     * @param mallId
     * @param userId
     * @param key
     * @return
     */
    public static String getTaiKooVicReservationKey(long mallId,int reservationCategory,long userId,String key) {
        return (reservationCategory==1?PurchaseStatisticsBusinessEnum.VICPRF.getCode()
                    :PurchaseStatisticsBusinessEnum.VICTRF.getCode())
                + SPLIT_SYMBOL_COlON + mallId +
                SPLIT_SYMBOL_COlON + userId + SPLIT_SYMBOL_COlON + key;
    }

    /**
     * Vic预约下午茶免费额度key
     * @param mallId
     * @param userId
     * @param key
     * @return
     */
    public static String getTaiKooVicReservationTeaKey(long mallId,long userId,String key) {
        return PurchaseStatisticsBusinessEnum.VICTF.getCode()
                + SPLIT_SYMBOL_COlON + mallId +
                SPLIT_SYMBOL_COlON + userId + SPLIT_SYMBOL_COlON + key;
    }

}
