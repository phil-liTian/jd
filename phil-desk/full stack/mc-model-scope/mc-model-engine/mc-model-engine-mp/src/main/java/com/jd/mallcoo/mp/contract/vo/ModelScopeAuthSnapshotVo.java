package com.jd.mallcoo.mp.contract.vo;

import java.util.List;

/** 权限审计中的权限快照。 */
public class ModelScopeAuthSnapshotVo {
    private List<String> permissions;

    public List<String> getPermissions() { return permissions; }
    public void setPermissions(List<String> permissions) { this.permissions = permissions; }
}
