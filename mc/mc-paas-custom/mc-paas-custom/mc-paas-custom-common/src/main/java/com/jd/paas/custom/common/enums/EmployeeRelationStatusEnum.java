package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业-员工关系状态
 */
public enum EmployeeRelationStatusEnum implements CommonEnum {
    /**
     * 在职
     */
    ACTIVE(1, "在职"),
    /**
     * 非企业员工
     */
    RESIGNED(2, "非企业员工");

    private final int code;
    private final String desc;

    EmployeeRelationStatusEnum(int code, String desc) {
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
