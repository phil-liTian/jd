package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import java.time.LocalDateTime;

/**
 * 系统层级前端实体
 */
public class SysAppDTO {

    /**
     * 数据主键
     */
    private long id;
    /**
     * 系统ID；来自基础字典
     */
    private Integer sysId;
    /**
     * 系统名称
     */
    private String sysName;
    /**
     * 系统层ID
     */
    private Integer appId;
    /**
     * 系统层名称
     */
    private String appName;
    /**
     * 备注
     */
    private String desc;
    /**
     * 菜单结构； 1：单纵结构；2：双纵结构
     */
    private Integer menuType;
    /**
     * 系统展示名称
     */
    private String disName;
    /**
     * 图标
     */
    private String icon;
    /**
     * 路径
     */
    private String url;
    /**
     * 头图
     */
    private String nameIcon;
    /**
     * 记录创建者id
     */
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    private String creator;

    /**
     * 记录创建时间
     */
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    private String updator;

    /**
     * 记录更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 数据状态
     */
    private int status;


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

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
