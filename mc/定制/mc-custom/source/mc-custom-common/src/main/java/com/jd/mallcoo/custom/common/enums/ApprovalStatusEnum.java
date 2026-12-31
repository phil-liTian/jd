package com.jd.mallcoo.custom.common.enums;

/**
 * @Description 审核状态枚举
 * @Author qianbingshun.1
 * @Date 2025/10/20 11:44
 **/
public enum ApprovalStatusEnum {
    PENDING(0, "审核中"),
    REJECT(1, "审核不通过"),
    PASS(2, "审核通过"),
    REMOVED(3, "已删除"),
    ;

    private final Integer code;

    private final String desc;

    ApprovalStatusEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ApprovalStatusEnum getApprovalStatusEnum(Integer code) {
        if (code == null) {
            return null;
        }
        for (ApprovalStatusEnum approvalStatusEnum : ApprovalStatusEnum.values()) {
            if (approvalStatusEnum.getCode().equals(code)) {
                return approvalStatusEnum;
            }
        }
        return null;
    }

    public static String getDescByCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (ApprovalStatusEnum approvalStatusEnum : ApprovalStatusEnum.values()) {
            if (approvalStatusEnum.getCode().equals(code)) {
                return approvalStatusEnum.getDesc();
            }
        }
        return null;
    }

}
