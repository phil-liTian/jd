package com.jd.mallcoo.mp.user.contract.pmsn;

/**
 * 新版菜单信息请求
 *
 * @author xingyuyang
 * @date 2022-04-22
 */
public class GetSysMenuPermissionRequest {
    /**
     * 菜单AppID
     */
    private Integer appId;

    /**
     * 权限配置ID
     */
    private Integer permissionConfigId;

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public Integer getPermissionConfigId() {
        return permissionConfigId;
    }

    public void setPermissionConfigId(Integer permissionConfigId) {
        this.permissionConfigId = permissionConfigId;
    }
}
