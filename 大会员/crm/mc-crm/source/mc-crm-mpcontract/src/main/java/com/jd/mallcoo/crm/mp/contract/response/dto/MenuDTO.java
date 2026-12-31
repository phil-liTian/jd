package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 菜单返回类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-24
 */
@ApiModel(value = "菜单")
public class MenuDTO {
    /**
     * 菜单标题
     */
    @ApiModelProperty(value = "菜单标题")
    public String title;

    /**
     * 菜单路由，当有子菜单时，字段为 null。
     */
    @ApiModelProperty(value = "菜单路由，当有子菜单时，字段为 null")
    public String path;

    /**
     * 是否隐藏
     */
    @ApiModelProperty(value = "是否隐藏")
    public Boolean hidden;

    /**
     * 菜单所需权限名
     */
    @ApiModelProperty(value = "菜单所需权限名")
    public String permission;

    /**
     * 是否是外链，当有子菜单时，字段为 null。
     */
    @ApiModelProperty(value = "是否是外链，当有子菜单时，字段为 null")
    public Boolean link;

    /**
     * 菜单打开方式，当有子菜单时，字段为 null。
     */
    @ApiModelProperty(value = "菜单打开方式，当有子菜单时，字段为 null")
    public String target;

    /**
     * 子菜单
     */
    @ApiModelProperty(value = "子菜单")
    public List<MenuDTO> children;
}
