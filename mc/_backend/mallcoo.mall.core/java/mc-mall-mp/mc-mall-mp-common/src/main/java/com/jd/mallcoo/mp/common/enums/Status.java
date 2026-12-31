package com.jd.mallcoo.mp.common.enums;

/**
 * 状态枚举
 * 对应 .NET: Mc.Mall.Enum.Status
 *
 * @author mallcoo
 */
public enum Status implements CommonEnum {
    Deleted(-1, "删除"),
    Freezed(0, "禁用"),
    Normal(1, "启用");

    private final int code;
    private final String desc;

    Status(int code, String desc) {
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

    /**
     * 根据code获取枚举
     *
     * @param code 代码
     * @return 枚举
     */
    public static Status fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (Status status : Status.values()) {
            if (status.getCode() == code) {
                return status;
            }
        }
        return null;
    }
}