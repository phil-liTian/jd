package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 审核状态
 * 有草稿时看草稿审核状态；无草稿时看当前线上版本最近一次审核结果；
 * 撤销审核或新建时为待提交审核
 */
public enum AuditStatus implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 待提交审核
     */
    PendingSubmit(1, "待提交审核"),

    /**
     * 审核中
     */
    Reviewing(2, "审核中"),

    /**
     * 审核驳回
     */
    Rejected(3, "审核驳回"),

    /**
     * 审核通过
     */
    Approved(4, "审核通过");

    private final int code;
    private final String desc;

    AuditStatus(int code, String desc) {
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
