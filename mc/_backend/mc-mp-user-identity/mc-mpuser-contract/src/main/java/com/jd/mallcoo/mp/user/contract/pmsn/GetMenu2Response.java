package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.mp.user.contract.pmsn.dto.Menu2DTO;

import java.util.ArrayList;
import java.util.List;

/**
 * 新版菜单信息返回
 *
 * @author xingyuyang
 * @date 2022-03-23
 */
public class GetMenu2Response {
    /**
     * 菜单名称
     */
    private String sysName;
    /**
     * 访问路径
     */
    private String sysUrl;
    /**
     * 菜单图标
     */
    private String sysIcon;
    /**
     * 菜单名称图片
     */
    private String nameIcon;
    /**
     * 菜单结构  1：单纵，2：双纵
     */
    private Integer sysMenuType;
    /**
     * 菜单列表
     */
    private List<Menu2DTO> menuList;

    public String getSysName() {
        return sysName;
    }

    public void setSysName(String sysName) {
        this.sysName = sysName;
    }

    public String getSysUrl() {
        return sysUrl;
    }

    public void setSysUrl(String sysUrl) {
        this.sysUrl = sysUrl;
    }

    public String getSysIcon() {
        return sysIcon;
    }

    public void setSysIcon(String sysIcon) {
        this.sysIcon = sysIcon;
    }

    public String getNameIcon() {
        return nameIcon;
    }

    public void setNameIcon(String nameIcon) {
        this.nameIcon = nameIcon;
    }

    public Integer getSysMenuType() {
        return sysMenuType;
    }

    public void setSysMenuType(Integer sysMenuType) {
        this.sysMenuType = sysMenuType;
    }

    public List<Menu2DTO> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<Menu2DTO> menuList) {
        this.menuList = menuList;
    }

    public GetMenu2Response() {
        this.menuList = new ArrayList<>();
    }
}
