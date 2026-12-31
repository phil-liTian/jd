package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 所属方类别（查询用）
 * 对应C#: BlevelType
 */
public enum BlevelType implements CommonEnum {

    /**
     * 无意义
     */
    None(0, "无意义"),

    /**
     * 集团
     */
    Group(1, "集团"),

    /**
     * 商场
     */
    Mall(2, "商场"),

    /**
     * 集团分配至商场
     */
    GroupToMall(3, "集团分配至商场"),

    /**
     * 商场 和 集团分配至商场 和 商户赠与商场
     */
    Mall_GroupToMall_ShopToMall(4, "商场 和 集团分配至商场 和 商户赠与商场"),

    /**
     * 商户
     */
    Shop(5, "商户"),

    /**
     * 商场 和 集团分配至商场 和 商户
     */
    Mall_GroupToMall_Shop(6, "商场 和 集团分配至商场 和 商户"),

    /**
     * 商户 和 商户赠与商场
     */
    Shop_And_ShopToMall(7, "商户 和 商户赠与商场"),

    /**
     * 商户赠与商场
     */
    ShopToMall(8, "商户赠与商场");

    private final int code;
    private final String desc;

    BlevelType(int code, String desc) {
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
