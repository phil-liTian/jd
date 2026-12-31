package com.jd.mallcoo.cardvoucher.enums;

/**
 * 通用枚举接口
 * 所有枚举类型必须实现此接口
 */
public interface CommonEnum {
    
    /**
     * 获取枚举编号
     * @return 枚举编号
     */
    int getCode();
    
    /**
     * 获取枚举描述
     * @return 枚举描述
     */
    String getDesc();
    
    /**
     * 根据编号获取枚举
     * @param code 枚举编号
     * @param enumClass 枚举类
     * @param <T> 枚举类型
     * @return 枚举实例，未找到返回null
     */
    static <T extends Enum<T> & CommonEnum> T getEnum(Integer code, Class<T> enumClass) {
        if (code == null) {
            return null;
        }
        for (T e : enumClass.getEnumConstants()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return null;
    }
}
