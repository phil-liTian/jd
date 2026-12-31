package com.jd.mallcoo.crm.common.converter;

/**
 * crm与用户中心 积分审核状态枚举值转换器
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
public class AuditStatusEnumValueConverter extends CommonEnumValueConverter {
    @Override
    public Integer toUserEnumValue(Integer crmEnumValue) {
        switch (crmEnumValue) {
            case 0:
                return 0;
            case 1:
                return 1;
            case 2:
                return -1;
            case 3:
                return 2;
            default:
                return crmEnumValue;
        }
    }

    @Override
    public Integer toCrmEnumValue(Integer userEnumValue) {
        switch (userEnumValue) {
            case 0:
                return 0;
            case 1:
                return 1;
            case -1:
                return 2;
            case 2:
                return 3;
            default:
                return userEnumValue;
        }
    }
}
