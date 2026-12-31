package com.jd.mallcoo.cardvoucher.contract.enums;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 分页类别（无页码）
 *
 * <p>枚举类型: PageType</p>
 * <p>枚举值: 0-无意义, 1-首页, 2-上一页, 3-下一页, 4-尾页</p>
 */
public enum PageType implements CommonEnum {

    None(0, "无意义"),
    HomePage(1, "首页"),
    PrevPage(2, "上一页"),
    NextPage(3, "下一页"),
    EndPage(4, "尾页");

    private final int code;
    private final String desc;

    PageType(int code, String desc) {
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
