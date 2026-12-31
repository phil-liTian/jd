package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:40
 * @Desc 操作类型
 */
public enum OperatorTypeEnum implements CommonEnum {

    /**
     * 认证
     */
    Certify(1,"认证"),

    /**
     * 认证删除
     */
    DELETE(2,"删除认证");

    private final int code;
    private final String desc;

    OperatorTypeEnum(int code, String desc) {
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
