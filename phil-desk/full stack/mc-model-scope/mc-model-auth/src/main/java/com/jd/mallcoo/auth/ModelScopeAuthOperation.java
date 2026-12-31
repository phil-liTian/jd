package com.jd.mallcoo.auth;

/** 权限审计操作类型。 */
public enum ModelScopeAuthOperation {
    CREATE(1, "授权"),
    UPDATE(2, "修改权限"),
    DELETE(3, "撤销权限");

    private final Integer code;
    private final String desc;

    ModelScopeAuthOperation(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
