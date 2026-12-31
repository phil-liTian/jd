package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户列表排列样式
 */
public enum ShopListDisplayType implements CommonEnum {
    
    NormalList(1, "通用列表"),
    BrandWall(2, "品牌墙");
    
    private final int code;
    private final String desc;
    
    ShopListDisplayType(int code, String desc) {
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

    /**
     * 根据code获取枚举值
     * @param code 枚举code
     * @return 枚举值，如果找不到返回NormalList
     */
    public static ShopListDisplayType fromCode(Integer code) {
        if (code == null) {
            return NormalList;
        }
        for (ShopListDisplayType type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return NormalList;
    }
}
