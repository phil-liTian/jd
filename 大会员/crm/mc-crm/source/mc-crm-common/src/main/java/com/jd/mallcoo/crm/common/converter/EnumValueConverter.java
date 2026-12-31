package com.jd.mallcoo.crm.common.converter;

/**
 * crm与用户中心枚举值转换器
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
public interface EnumValueConverter {
    /**
     * 转换成用户中心的枚举值
     *
     * @param crmEnumValue crm的枚举值
     * @return
     */
    Integer toUserEnumValue(Integer crmEnumValue);

    /**
     * 转换成crm的枚举值
     *
     * @param userEnumValue 用户中心的枚举值
     * @return
     */
    Integer toCrmEnumValue(Integer userEnumValue);
}
