package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.mp.user.contract.BasePageRequest;

/**
 * 查询系统权限配置请求
 *
 * @author xingyuyang
 * @date 2022-04-21
 */
public class GetSysPermissionConfigRequest extends BasePageRequest {
    /**
     * 菜单AppID
     */
    private Integer permissionType;
    /**
     * 商场ID
     */
    private Long mallId;
    /**
     * 集团ID
     */
    private Long mallGroupId;

    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }
}
