package com.jd.mallcoo.mp.user.contract.pmsn.dto;


import java.util.ArrayList;
import java.util.List;

/**
 * 菜单
 *
 * @author xingyuyang
 * @date 2022-03-23
 */
public class Menu2DTO {
    /**
     * 菜单ID
     */
    private Long id;
    /**
     * 菜单名称
     */
    private String name;
    /**
     * 菜单图标
     */
    private String icon;
    /**
     * 访问路径
     */
    private String url;
    /**
     * 下属路径
     */
    private List<String> childUrlList;
    /**
     * 交互类型：1：点击打开页面，2：点击抽屉展示下级菜单，3：点击悬浮展示下嫉菜单
     */
    private Integer menuType;
    /**
     * 打开页面方式：1：当前页，2：新开页
     */
    private Integer target;
//    /**
//     * 是否显示
//     */
//    private Boolean isDisplay;
    /**
     * 所属站点
     */
    private Integer siteId;
    /**
     * 菜单排序
     */
    private Integer rank;
    /**
     * 父级ID
     */
    private Long parentId;
    /**
     * 子菜单
     */
    private List<Menu2DTO> childMenuList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public List<String> getChildUrlList() {
        return childUrlList;
    }

    public void setChildUrlList(List<String> childUrlList) {
        this.childUrlList = childUrlList;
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

//    public Boolean getIsDisplay() {
//        return isDisplay;
//    }
//
//    public void setIsDisplay(Boolean isDisplay) {
//        this.isDisplay = isDisplay;
//    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public List<Menu2DTO> getChildMenuList() {
        return childMenuList;
    }

    public void setChildMenuList(List<Menu2DTO> childMenuList) {
        this.childMenuList = childMenuList;
    }

    public Integer getSiteId() {
        return siteId;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public void setSiteId(Integer siteId) {
        this.siteId = siteId;
    }

    public Menu2DTO() {
        this.childMenuList = new ArrayList<>();
    }
}
