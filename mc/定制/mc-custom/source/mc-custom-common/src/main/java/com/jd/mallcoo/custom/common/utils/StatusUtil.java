package com.jd.mallcoo.custom.common.utils;

import com.jd.mallcoo.custom.common.enums.OrderStatusEnum;
import com.jd.mallcoo.custom.common.enums.RightsStatusEnum;

import java.time.LocalDateTime;

//权益转换工具类
public class StatusUtil {

    public static String getRightsStatusStr(LocalDateTime timeCompare, LocalDateTime timeOne, LocalDateTime timeTwo){
        if (timeCompare.isBefore(timeOne)) {
            return RightsStatusEnum.FOR_EFFECT.getDesc();
        }
        if (timeCompare.isAfter(timeTwo)) {
            return RightsStatusEnum.EXPIRED.getDesc();
        }
        return RightsStatusEnum.EFFECT.getDesc();
    }

    public static String getOrderStatusStr(LocalDateTime timeCompare, LocalDateTime timeOne, LocalDateTime timeTwo){
        if (timeCompare.isBefore(timeOne)) {
            return OrderStatusEnum.FOR_EFFECT.getDesc();
        }else if (timeCompare.isAfter(timeTwo)){
            return OrderStatusEnum.EXPIRED.getDesc();
        }
        return OrderStatusEnum.EFFECT.getDesc();
    }
}
