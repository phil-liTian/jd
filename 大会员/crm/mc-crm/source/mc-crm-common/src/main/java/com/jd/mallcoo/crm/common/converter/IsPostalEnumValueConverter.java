package com.jd.mallcoo.crm.common.converter;

/**
 * @author yuanchengman
 * @date 2022-03-01
 */
public class IsPostalEnumValueConverter extends CommonEnumValueConverter {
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
            default:
                return null;
        }
    }

    @Override
    public Integer toCrmEnumValue(Integer userEnumValue) {
        if(userEnumValue==null){
            return 0;
        }
        switch (userEnumValue) {
            case 0:
                return 1;
            case 1:
                return 2;
            default:
                return 0;
        }
    }
}
