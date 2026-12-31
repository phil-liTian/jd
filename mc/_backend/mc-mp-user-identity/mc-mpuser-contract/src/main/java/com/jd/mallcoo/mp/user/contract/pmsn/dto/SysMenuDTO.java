package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import java.util.List;

/**
 * 系统菜单前端实体
 *
 * @author xingyuyang
 * @date 2022-03-29
 */
public class SysMenuDTO {

    /**
     * 主键
     */
    private long id;
    /**
     * 菜单标题名称
     */
    private String name;
    /**
     * 备注
     */
    private String desc;
    /**
     * 菜单交互类型；1：点击打开页面；2:抽屉展示下级菜单;3：悬浮展示下级菜单；
     */
    private Integer menuType;
    /**
     * 打开方式；1:当前页；2：新菜单
     */
    private Integer target;
    /**
     * 图标
     */
    private String icon;
    /**
     * 页面路径
     */
    private String url;
    /**
     * 下属路径
     */
    private String childUrl;

    /**
     * 权限点集合
     */
    private List<Long> permissionIdList;

    private List<Long> relatedPermissionIdList;
    /**
     * 站点集合
     */
    private List<Long> siteIdList;

    private List<Long> menuSiteIdList;
    /**
     * 排序权重
     */
    private Integer rank;

    /**
     * 展示范围类型；0：全部展示；1：不在选择项目内展示；2：仅在选择项目内展示；
     */
    private Integer rangeType;

    /**
     * 展示范围的商场集合（rangeType为1/2则必须有值）
     */
    private List<Long> mallIdList;

    /**
     * crm类型，如有值，则按商场crm类型展示
     */
    private List<Integer> crmType;

    /**
     * 是否受维保控制  1：是  0：否
     */
    private Integer maintControl;

    /**
     * 受维保控制的产品Code
     */
    private String prodCode;

    /**
     * 是否隐藏 1:是  0：否
     */
    private Integer hide;

    /**
     * 父级ID
     */
    private Long parentId;

    /**
     * 旧版菜单分组ID；各菜单独立配置，0是有效分组。
     */
    private Integer legacyGroupId;

    /**
     * 系统层ID
     */
    private Integer appId;

    /**
     * 系统层名称
     */
    private String appName;

    /**
     * 系统ID（继承自系统层级）
     */
    private Integer sysId;

    /**
     * 子菜单
     */
    private List<SysMenuDTO> childMenuList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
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

    public Integer getMenuType() {
        return menuType;
    }

    public void setMenuType(Integer menuType) {
        this.menuType = menuType;
    }

    public Integer getTarget() {
        return target;
    }

    public void setTarget(Integer target) {
        this.target = target;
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

    public String getChildUrl() {
        return childUrl;
    }

    public void setChildUrl(String childUrl) {
        this.childUrl = childUrl;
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

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public Integer getRangeType() {
        return rangeType;
    }

    public void setRangeType(Integer rangeType) {
        this.rangeType = rangeType;
    }

    public List<Long> getMallIdList() {
        return mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }

    public List<Integer> getCrmType() {
        return crmType;
    }

    public void setCrmType(List<Integer> crmType) {
        this.crmType = crmType;
    }

    public Integer getMaintControl() {
        return maintControl;
    }

    public void setMaintControl(Integer maintControl) {
        this.maintControl = maintControl;
    }

    public String getProdCode() {
        return prodCode;
    }

    public void setProdCode(String prodCode) {
        this.prodCode = prodCode;
    }

    public Integer getHide() {
        return hide;
    }

    public void setHide(Integer hide) {
        this.hide = hide;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Integer getLegacyGroupId() {
        return legacyGroupId;
    }

    public void setLegacyGroupId(Integer legacyGroupId) {
        this.legacyGroupId = legacyGroupId;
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

    public Integer getSysId() {
        return sysId;
    }

    public void setSysId(Integer sysId) {
        this.sysId = sysId;
    }

    public List<SysMenuDTO> getChildMenuList() {
        return childMenuList;
    }

    public void setChildMenuList(List<SysMenuDTO> childMenuList) {
        this.childMenuList = childMenuList;
    }

    public List<Long> getRelatedPermissionIdList() {
        return relatedPermissionIdList;
    }

    public void setRelatedPermissionIdList(List<Long> relatedPermissionIdList) {
        this.relatedPermissionIdList = relatedPermissionIdList;
    }

    public List<Long> getMenuSiteIdList() {
        return menuSiteIdList;
    }

    public void setMenuSiteIdList(List<Long> menuSiteIdList) {
        this.menuSiteIdList = menuSiteIdList;
    }
}
