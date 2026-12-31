package com.jd.mallcoo.mp.user.pojo;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "SysMenu")
public class SysMenu extends EntityBase {

    /**
     * 菜单名称
     */
    @Field("Name")
    private String name;
    /**
     * 备注
     */
    @Field("Desc")
    private String desc;
    /**
     * 菜单交互类型；1：点击打开页面；2:抽屉展示下级菜单;3：悬浮展示下级菜单；
     */
    @Field("MenuType")
    private Integer menuType;
    /**
     * 打开方式；1:当前页；2：新菜单
     */
    @Field("Target")
    private Integer target;
    /**
     * 图标
     */
    @Field("Icon")
    private String icon;
    /**
     * 访问路径
     */
    @Field("Url")
    private String url;
    /**
     * 下属路径
     */
    @Field("ChildUrl")
    private String childUrl;

    /**
     * 权限代码
     */
    @Field("PermissionIDList")
    private List<Long> permissionIdList;

    @Field("RelatedPermissionIdList")
    private List<Long> relatedPermissionIdList;
    /**
     * 站点ID
     */
    @Field("SiteIDList")
    private List<Long> siteIdList;

    @Field("MenuSiteIdList")
    private List<Long> menuSiteIdList;
    /**
     * 排序权重
     */
    @Field("Rank")
    private Integer rank;
    /**
     * 展示范围类型；0：全部展示；1：不在选择项目内展示；2：仅在选择项目内展示；
     */
    @Field("RangeType")
    private Integer rangeType;
    /**
     * 商场集合
     */
    @Field("MallIDList")
    private List<Long> mallIdList;
    /**
     * CRM类型
     */
    @Field("CRMType")
    private List<Integer> crmType;
    /**
     * 是否维保控制  1：是  0 否
     */
    @Field("MaintControl")
    private Integer maintControl;
    /**
     * 维保产品Code
     */
    @Field("ProdCode")
    private String prodCode;
    /**
     * 是否隐藏  1：是   0：否
     */
    @Field("Hide")
    private Integer hide;
    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentId;
    /**
     * 旧站点菜单分组ID，用于一级菜单高亮。
     * 各菜单独立配置，接口不继承父菜单的值。
     * null表示未配置，0是有效分组；与业务集团ID无关。
     */
    @Field("LegacyGroupID")
    private Integer legacyGroupId;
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
     * 系统ID
     */
    @Field("SysID")
    private Integer sysId;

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

    public List<Long> getSiteIdList() {
        return siteIdList;
    }

    public void setSiteIdList(List<Long> siteIdList) {
        this.siteIdList = siteIdList;
    }

    public Integer getSysId() {
        return sysId;
    }

    public void setSysId(Integer sysId) {
        this.sysId = sysId;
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
