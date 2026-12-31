package com.jd.mallcoo.mp.user.contract.pmsn;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 系统层级新增请求
 *
 * @author xingyuyang
 * @date 2022-03-28
 */
public class SaveSysAppRequest {

    /**
     * 主键
     */
    private long id;

    /**
     * 系统ID；来自基础字典
     */
    @NotNull(message = "请传入系统ID")
    private Integer sysId;
    /**
     * 系统名称
     */
    @NotBlank(message = "请传入系统名称")
    private String sysName;
    /**
     * 系统层ID
     */
    @NotNull(message = "请传入系统层ID")
    private Integer appId;
    /**
     * 系统层名称
     */
    @NotBlank(message = "请传入系统层名称")
    private String appName;
    /**
     * 备注
     */
    private String desc;
    /**
     * 菜单结构； 1：单纵结构；2：双纵结构
     */
    @NotNull(message = "请传入菜单结构")
    private Integer menuType;
    /**
     * 系统展示名称
     */
    @NotBlank(message = "请传入系统展示名称")
    private String disName;
    /**
     * 图标
     */
    private String icon;
    /**
     * 路径
     */
    @NotBlank(message = "请传入系统路径")
    private String url;
    /**
     * 头图
     */
    private String nameIcon;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getSysId() {
        return sysId;
    }

    public void setSysId(Integer sysId) {
        this.sysId = sysId;
    }

    public String getSysName() {
        return sysName;
    }

    public void setSysName(String sysName) {
        this.sysName = sysName;
    }

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getMenuType() {
        return menuType;
    }

    public void setMenuType(Integer menuType) {
        this.menuType = menuType;
    }

    public String getDisName() {
        return disName;
    }

    public void setDisName(String disName) {
        this.disName = disName;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getNameIcon() {
        return nameIcon;
    }

    public void setNameIcon(String nameIcon) {
        this.nameIcon = nameIcon;
    }


}
