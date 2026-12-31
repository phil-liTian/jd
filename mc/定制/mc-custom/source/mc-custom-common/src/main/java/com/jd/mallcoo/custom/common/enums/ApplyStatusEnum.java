package com.jd.mallcoo.custom.common.enums;

/**
 * 申请状态
 */
public enum ApplyStatusEnum implements CommonEnum{
    /**
     * 待审批
     */
    PENDING_APPLY(1, "待审批"),
    /**
     * 申请成功
     */
    SUCCESS_APPLY(2, "申请成功"),
    /**
     * 申请驳回
     */
    REJECT_APPLY(3, "申请驳回"),
    /**
     * 取消申请
     */
    CANCEL_APPLY(4, "取消申请");

    private final int code;
    private final String desc;

    ApplyStatusEnum(int code, String desc) {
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
