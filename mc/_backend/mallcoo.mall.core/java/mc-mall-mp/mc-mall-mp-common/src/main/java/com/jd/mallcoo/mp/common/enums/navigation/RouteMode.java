package com.jd.mallcoo.mp.common.enums.navigation;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * RouteMode
 */
public enum RouteMode implements CommonEnum {
    modeDefault(1, "默认策略"),
    modePreferElevator(2, "电梯优先"),
    modePreferEscalator(3, "扶梯优先"),
    modePreferStairs(4, "步梯优先");
    
    private final int code;
    private final String desc;
    
    RouteMode(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
