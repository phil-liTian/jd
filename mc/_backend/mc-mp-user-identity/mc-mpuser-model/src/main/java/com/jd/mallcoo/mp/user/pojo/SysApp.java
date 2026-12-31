package com.jd.mallcoo.mp.user.pojo;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "SysApp")
public class SysApp extends EntityBase {

    /**
     * 系统ID；来自基础字典
     */
    @Field("SysID")
    private Integer sysId;
    /**
     * 系统名称
     */
    @Field("SysName")
    private String sysName;
    /**
     * 系统层ID
     */
    @Field("APPID")
    private Integer appId;
    /**
     * 系统层名称
     */
    @Field("APPName")
    private String appName;
    /**
     * 备注
     */
    @Field("Desc")
    private String desc;
    /**
     * 菜单结构； 1：单纵结构；2：双纵结构
     */
    @Field("MenuType")
    private Integer menuType;
    /**
     * 系统展示名称
     */
    @Field("DisName")
    private String disName;
    /**
     * 图标
     */
    @Field("Icon")
    private String icon;
    /**
     * 路径
     */
    @Field("Url")
    private String url;
    /**
     * 头图
     */
    @Field("NameIcon")
    private String nameIcon;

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
