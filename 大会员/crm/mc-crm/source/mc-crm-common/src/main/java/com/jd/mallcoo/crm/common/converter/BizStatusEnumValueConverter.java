package com.jd.mallcoo.crm.common.converter;

/**
 * crm与用户中心 数据状态枚举值转换器
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
public class BizStatusEnumValueConverter extends CommonEnumValueConverter {
    @Override
    public Integer toUserEnumValue(Integer crmEnumValue) {
        switch (crmEnumValue) {
            case 2:
                return 0;
            case 3:
                return -1;
            default:
                return 1;
        }
    }

    @Override
    public Integer toCrmEnumValue(Integer userEnumValue) {
        switch (userEnumValue) {
            case 0:
                return 2;
            case -1:
                return 3;
            default:
                return 1;
        }
    }
}
