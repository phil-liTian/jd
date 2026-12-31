package com.jdd.mallcoo.risk.control.common.autofill;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
public enum AutofillTypeEnum {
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


    AutofillTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

}
