package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * TicketType
 */
public enum TicketType implements CommonEnum {
    None(-1, "无"),
    PaperTicket(0, "纸质票"),
    ShopTicket(1, "到店领取的电子票(本地电子票)"),
    MobileTicket(2, "移动端领取的电子票(远程电子票)"),
    ConvertedTicket(3, "由纸质票转化而来的电子票"),
    WebAppTicket(4, "webApp端领取的电子票"),
    KioskTicket(5, "商场Kiosk领取的票");
    
    private final int code;
    private final String desc;
    
    TicketType(int code, String desc) {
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
