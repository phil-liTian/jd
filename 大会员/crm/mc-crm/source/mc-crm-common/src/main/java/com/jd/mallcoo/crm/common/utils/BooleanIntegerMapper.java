package com.jd.mallcoo.crm.common.utils;

import org.springframework.stereotype.Component;

@Component
public class BooleanIntegerMapper {

    public int booleanToInteger(Boolean value) {
        if (value == null) {
            return 0;
        }
        return value ? 1 : 0;
    }

    public boolean integerToBoolean(Integer value) {
        if (value == null) {
            return false;
        }
        return value.equals(1);
    }

}
