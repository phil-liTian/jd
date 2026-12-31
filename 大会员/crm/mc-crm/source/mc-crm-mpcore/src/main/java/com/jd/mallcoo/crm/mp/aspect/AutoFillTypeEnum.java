package com.jd.mallcoo.crm.mp.aspect;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
public enum AutoFillTypeEnum {
    /**
     * 插入
     */
    INSERT(1),
    /**
     * 更新
     */
    UPDATE(2);

    /**
     * 枚举值
     */
    private final int code;


    AutoFillTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

}
