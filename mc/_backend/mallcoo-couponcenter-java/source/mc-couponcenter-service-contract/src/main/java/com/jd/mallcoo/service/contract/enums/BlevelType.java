package com.jd.mallcoo.service.contract.enums; /**
 * 所属方类别（查询用）
 */
import com.jd.mallcoo.enums.CommonEnum;

public enum BlevelType implements CommonEnum {
    /**
     * 无意义 | 0
     */
    None(0, "无意义"),

    /**
     * 集团 | 1
     */
    Group(1, "集团"),

    /**
     * 商场 | 2
     */
    Mall(2, "商场"),

    /**
     * 集团分配至商场 | 3
     */
    GroupToMall(3, "集团分配至商场"),

    /**
     * 商场 和 集团分配至商场 和 商户赠与商场 | 4
     */
    Mall_GroupToMall_ShopToMall(4, "商场 和 集团分配至商场 和 商户赠与商场"),

    /**
     * 商家 | 5
     */
    Shop(5, "商家");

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
