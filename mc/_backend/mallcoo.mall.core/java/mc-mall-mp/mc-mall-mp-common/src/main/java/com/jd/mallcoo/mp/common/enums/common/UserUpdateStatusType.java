package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 用户更新状态类型
 *
 * @author mallcoo
 */
public enum UserUpdateStatusType implements CommonEnum {
    /**
     * 未更新
     */
    NOT_UPDATED(0, "未更新"),
    /**
     * 已更新
     */
    UPDATED(1, "已更新"),
    /**
     * 更新失败
     */
    UPDATE_FAILED(2, "更新失败");

    private final int code;
    private final String desc;

    UserUpdateStatusType(int code, String desc) {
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
