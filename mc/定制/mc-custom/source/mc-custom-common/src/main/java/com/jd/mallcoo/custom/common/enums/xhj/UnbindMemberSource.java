package com.jd.mallcoo.custom.common.enums.xhj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-06-23
 */
public enum UnbindMemberSource implements CommonEnum {
    None(0,"None"),
    user(1,"用户自行解绑"),
    ThePoint(2,"ThePoint推送解绑"),
    MobileChange(3,"手机号变更"),
    UserLogout(4,"用户注销"),

    UserStatusChange(5,"状态变更"),

    ThePoint_UpdateStatus(6,"ThePoint推送状态变更");
    private final int code;
    private final String desc;
    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
    UnbindMemberSource(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
