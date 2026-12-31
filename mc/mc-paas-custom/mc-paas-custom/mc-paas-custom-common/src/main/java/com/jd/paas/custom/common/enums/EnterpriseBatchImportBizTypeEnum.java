package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入业务类型
 */
public enum EnterpriseBatchImportBizTypeEnum implements CommonEnum {
    /**
     * 企业档案
     */
    ENTERPRISE(1, "企业档案"),
    /**
     * 企业员工关系
     */
    EMPLOYEE(2, "企业员工关系");

    private final int code;
    private final String desc;

    EnterpriseBatchImportBizTypeEnum(int code, String desc) {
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
