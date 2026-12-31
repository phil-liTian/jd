package com.jd.mallcoo.mp.user.contract.pmsn;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 单独配置系统菜单的旧版分组ID。
 */
public class UpdateSysMenuLegacyGroupIdRequest {

    @NotNull(message = "请传入菜单ID")
    @Min(value = 1, message = "菜单ID必须大于0")
    private Long id;

    /**
     * 一级菜单配置，子菜单由Frame接口继承；0是有效分组。
     */
    @NotNull(message = "请传入LegacyGroupID")
    private Integer legacyGroupId;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getLegacyGroupId() {
        return legacyGroupId;
    }

    public void setLegacyGroupId(Integer legacyGroupId) {
        this.legacyGroupId = legacyGroupId;
    }
}
