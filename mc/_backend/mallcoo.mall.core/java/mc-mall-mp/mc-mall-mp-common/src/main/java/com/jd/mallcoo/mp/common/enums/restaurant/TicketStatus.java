package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 票据状态
 */
public enum TicketStatus implements CommonEnum {
    Canceled(-1, "用户已取消"),
    Passed(0, "过号未到达"),
    Normal(1, "已领号"),
    Arrived(2, "用户已到达"),
    Processing(3, "处理中（适用于遥控餐厅等异步领号的设备）"),
    Yelling(4, "叫号"),
    Error(5, "失败");
    
    private final int code;
    private final String desc;
    
    TicketStatus(int code, String desc) {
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
