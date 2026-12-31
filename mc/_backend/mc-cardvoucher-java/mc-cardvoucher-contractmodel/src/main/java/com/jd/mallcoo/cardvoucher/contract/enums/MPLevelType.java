package com.jd.mallcoo.cardvoucher.contract.enums;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 后台层级（内部业务流转用）
 *
 * <p>枚举类型: MPLevelType</p>
 * <p>枚举值: 0-无意义, 1-集团层, 2-商场层, 3-商家层</p>
 */
public enum MPLevelType implements CommonEnum {

    None(0, "无意义"),
    Group(1, "集团层"),
    Mall(2, "商场层"),
    Shop(3, "商家层");

    private final int code;
    private final String desc;

    MPLevelType(int code, String desc) {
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
