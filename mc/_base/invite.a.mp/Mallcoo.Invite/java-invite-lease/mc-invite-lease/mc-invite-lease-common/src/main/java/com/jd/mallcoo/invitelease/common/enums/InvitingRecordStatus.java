package com.jd.mallcoo.invitelease.common.enums;

public enum InvitingRecordStatus {
    /**
     * 邀请成功
     */
    INVITE_SUCCESS(1, "邀请成功"),

    /**
     * 邀请中
     */
    INVITING(0, "邀请中"),

    /**
     * 邀请失败
     */
    INVITE_FAIL(-1, "邀请失败");

    private final int code;
    private final String description;

    InvitingRecordStatus(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }

    /**
     * 根据code获取枚举值
     */
    public static InvitingRecordStatus getByCode(int code) {
        for (InvitingRecordStatus status : values()) {
            if (status.getCode() == code) {
                return status;
            }
        }
        return null;
    }
}
