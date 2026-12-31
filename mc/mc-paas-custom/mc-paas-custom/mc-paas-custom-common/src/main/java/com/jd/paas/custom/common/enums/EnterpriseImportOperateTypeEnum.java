package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入操作类型（本期仅实现新增，解绑预留）
 */
public enum EnterpriseImportOperateTypeEnum implements CommonEnum {
    /**
     * 新增企业
     */
    ADD(1, "新增"),
    /**
     * 解绑（预留，本期不实现）
     */
    UNBIND(2, "解绑");

    private final int code;
    private final String desc;

    EnterpriseImportOperateTypeEnum(int code, String desc) {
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
