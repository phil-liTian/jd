package com.jd.mallcoo.custom.common.enums.xtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 保级记录执行状态
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public enum ProcessingStatusEnum implements CommonEnum {

    /**
     * 执行失败
     */
    EXE_FAIL(-1,"执行失败"),
    /**
     * 未执行
     */
    UNENFORCED(0,"未执行"),
    /**
     * 执行中
     */
    EXECUTING(1,"执行中"),
    /**
     * 执行成功
     */
    EXE_SUCCESS(2,"执行成功");
    private final int code;
    private final String desc;

    ProcessingStatusEnum(int code, String desc) {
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
