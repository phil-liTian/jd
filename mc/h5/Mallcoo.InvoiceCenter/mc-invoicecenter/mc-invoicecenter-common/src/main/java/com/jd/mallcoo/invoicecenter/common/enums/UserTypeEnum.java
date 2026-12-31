package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 15:59
 * @desc : 文件描述
 */
public enum UserTypeEnum implements CommonEnum{
    /**
     * C端用户
     */
    CUser(1, "C端用户"),
    /**
     * 后台用户
     */
    MPUser(2, "后台用户");

    private final int code;
    private final String desc;

    UserTypeEnum(int code, String desc) {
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
