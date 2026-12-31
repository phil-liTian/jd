package com.jd.mallcoo.crm.common.converter;

/**
 * crm与用户中心 普通枚举转换器<br/>
 * 大部分枚举值都是相差1
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
public class CommonEnumValueConverter implements EnumValueConverter {

    public CommonEnumValueConverter() {
    }

    @Override
    public Integer toUserEnumValue(Integer crmEnumValue) {
        if (crmEnumValue == null || crmEnumValue == 0) {
            return null;
        }
        return crmEnumValue - 1;
    }

    @Override
    public Integer toCrmEnumValue(Integer userEnumValue) {
        if (userEnumValue == null) {
            return null;
        }
        return userEnumValue + 1;
    }
}
