package com.jd.mallcoo.mp.user.contract.pmsn;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 系统权限保存请求
 *
 * @author xingyuyang
 * @date 2022-04-21
 */
public class SaveSysPermissionRequest {

    /**
     * 主键
     */
    private long id;

    /**
     * 所属系统层ID
     */
    private Long appId;
    /**
     * 所属菜单ID
     */
    @NotBlank(message = "请传入所属菜单ID")
    private Long menuId;
    /**
     * 所属权限配置ID
     */
    @NotBlank(message = "请传入所属权限配置ID")
    private Long permissionConfigId;
    /**
     * 权限名称
     */
    @NotNull(message = "请传入权限名称")
    private String name;
    /**
     * 备注
     */
    @NotNull(message = "请传入备注信息")
    private String desc;
    /**
     * 元权限集合
     */
    @NotBlank(message = "请传入元权限集合")
    private List<Long> permissionIdList;
    /**
     * 元权限所属站点集合
     */
    private List<Long> siteIdList;
    /**
     * 权限类型  1：标准；2:定制
     */
    private Integer permissionType;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getAppId() {
        return appId;
    }

    public void setAppId(Long appId) {
        this.appId = appId;
    }

    public Long getMenuId() {
        return menuId;
    }

    public void setMenuId(Long menuId) {
        this.menuId = menuId;
    }

    public String getName() {
        return name;
    }

    public Long getPermissionConfigId() {
        return permissionConfigId;
    }

    public void setPermissionConfigId(Long permissionConfigId) {
        this.permissionConfigId = permissionConfigId;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public List<Long> getPermissionIdList() {
        return permissionIdList;
    }

    public void setPermissionIdList(List<Long> permissionIdList) {
        this.permissionIdList = permissionIdList;
    }

    public List<Long> getSiteIdList() {
        return siteIdList;
    }

    public void setSiteIdList(List<Long> siteIdList) {
        this.siteIdList = siteIdList;
    }

    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }
}
