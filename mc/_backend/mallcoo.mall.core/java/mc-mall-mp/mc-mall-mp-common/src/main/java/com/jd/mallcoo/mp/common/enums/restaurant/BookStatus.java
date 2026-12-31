package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * BookStatus
 */
public enum BookStatus implements CommonEnum {
    Confirm(1, "已确认"),
    Untreated(2, "未处理"),
    Eated(3, "已就餐"),
    UnEated(4, "未就餐"),
    Canceled(-1, "已取消"),
    Deleted(5, "已删除"),
    Reserved(6, "留座"),
    Eating(7, "就餐中"),
    Refused(8, "商户拒绝"),
    Processing(9, "正在处理中");
    
    private final int code;
    private final String desc;
    
    BookStatus(int code, String desc) {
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
