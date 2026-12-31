package com.jd.mallcoo.mp.user.contract.pmsn;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 系统权限配置保存请求
 *
 * @author xingyuyang
 * @date 2022-04-21
 */
public class SaveSysPermissionConfigRequest {

    /**
     * 主键
     */
    private long id;

    /**
     * 组织类型；1：集团；2：项目
     */
    private Integer configType;
    /**
     * 商场ID
     */
    private Long mallId;
    /**
     * 商场名称
     */
    private String mallName;
    /**
     * 集团ID
     */
    private Long mallGroupId;
    /**
     * 集团名称
     */
    private String mallGroupName;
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

    public Integer getConfigType() {
        return configType;
    }

    public void setConfigType(Integer configType) {
        this.configType = configType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public String getMallGroupName() {
        return mallGroupName;
    }

    public void setMallGroupName(String mallGroupName) {
        this.mallGroupName = mallGroupName;
    }

    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }
}
