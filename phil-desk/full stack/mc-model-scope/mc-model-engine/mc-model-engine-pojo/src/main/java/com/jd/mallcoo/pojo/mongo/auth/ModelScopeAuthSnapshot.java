package com.jd.mallcoo.pojo.mongo.auth;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/** 权限审计中的扁平权限快照。 */
public class ModelScopeAuthSnapshot {
    /** 变更时生效的权限枚举名称。 */
    @Field("permissions")
    private List<String> permissions;

    public List<String> getPermissions() { return permissions; }
    public void setPermissions(List<String> permissions) { this.permissions = permissions; }
}
