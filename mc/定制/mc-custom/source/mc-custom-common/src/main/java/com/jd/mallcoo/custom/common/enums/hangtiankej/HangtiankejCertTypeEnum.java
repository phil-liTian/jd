package com.jd.mallcoo.custom.common.enums.hangtiankej;

/**
 * 认证类型枚举
 * @author JoyCode
 * @date 2025-03-06
 */
public enum HangtiankejCertTypeEnum {
    
    /**
     * 写字楼
     */
    OFFICE(1, "写字楼"),
    
    /**
     * 酒店
     */
    HOTEL(2, "酒店");
    
    private final Integer code;
    private final String desc;
    
    HangtiankejCertTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    public Integer getCode() {
        return code;
    }
    
    public String getDesc() {
        return desc;
    }
    
    public static HangtiankejCertTypeEnum getByCode(Integer code) {
        for (HangtiankejCertTypeEnum typeEnum : values()) {
            if (typeEnum.getCode().equals(code)) {
                return typeEnum;
            }
        }
        return null;
    }
}