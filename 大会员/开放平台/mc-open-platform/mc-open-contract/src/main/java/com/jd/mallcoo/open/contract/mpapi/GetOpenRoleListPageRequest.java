package com.jd.mallcoo.open.contract.mpapi;

/**
 * @author zhangzhiheng19
 */
public class GetOpenRoleListPageRequest extends BasePageRequest {

    private String roleName;

    public String getRoleName() {
        return roleName;
    }

    public void setRoleName(String roleName) {
        this.roleName = roleName;
    }
}
