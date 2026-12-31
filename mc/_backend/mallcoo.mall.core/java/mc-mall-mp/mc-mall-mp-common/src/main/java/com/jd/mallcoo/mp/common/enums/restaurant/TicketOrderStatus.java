package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 票据订单状态
 */
public enum TicketOrderStatus implements CommonEnum {
    Closed(-2, "已关闭"),
    Canceled(-1, "已取消"),
    UnKnow(0, "--"),
    Dealing(1, "处理中"),
    Finshed(2, "已完成");
    
    private final int code;
    private final String desc;
    
    TicketOrderStatus(int code, String desc) {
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
