package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public enum ProjectTypeEnum {
    /**
     * 未知
     */
    NONE(0),
    /**
     * 购物中心
     */
    MALL(1),
    /**
     * 写字楼
     */
    OFFICE_BUILDING(2),
    /**
     * 住宅
     */
    HOUSE(3),
    /**
     * 酒店
     */
    HOTEL(4),
    /**
     * 其他
     */
    OTHER(5);

    /**
     * 枚举值
     */
    private final int code;

    private static final ProjectTypeEnum[] VALUES = ProjectTypeEnum.values();

    ProjectTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static ProjectTypeEnum getEnum(int code) {
        for (ProjectTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
