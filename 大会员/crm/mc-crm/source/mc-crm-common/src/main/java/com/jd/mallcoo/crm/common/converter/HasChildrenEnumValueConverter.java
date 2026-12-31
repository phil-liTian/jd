package com.jd.mallcoo.crm.common.converter;

/**
 * @author yuanchengman
 * @date 2023-02-06
 */
public class HasChildrenEnumValueConverter extends CommonEnumValueConverter {
    @Override
    public Integer toUserEnumValue(Integer crmEnumValue) {
        if(crmEnumValue==null){
            return crmEnumValue;
        }
        switch (crmEnumValue) {
            case 1:
                return 0;
            case 2:
                return 1;
            case 3:
                return 2;
            default:
                return crmEnumValue;
        }
    }

    @Override
    public Integer toCrmEnumValue(Integer userEnumValue) {
        if(userEnumValue==null){
            return userEnumValue;
        }
        switch (userEnumValue) {
            case 0:
                return 1;
            case 1:
                return 2;
            case 2:
                return 3;
            default:
                return userEnumValue;
        }
    }
}
