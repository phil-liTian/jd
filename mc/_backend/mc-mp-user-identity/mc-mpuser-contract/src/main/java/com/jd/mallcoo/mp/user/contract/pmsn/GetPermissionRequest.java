package com.jd.mallcoo.mp.user.contract.pmsn;

import java.util.List;

/**
 * @author xingyuyang
 * @date 0200-4-1
 * 查询权限数据请求
 */
public class GetPermissionRequest {

    List<Long> permissionIds;

    List<Long> siteIds;

    public List<Long> getPermissionIds() {
        return permissionIds;
    }

    public void setPermissionIds(List<Long> permissionIds) {
        this.permissionIds = permissionIds;
    }

    public List<Long> getSiteIds() {
        return siteIds;
    }

    public void setSiteIds(List<Long> siteIds) {
        this.siteIds = siteIds;
    }
}
