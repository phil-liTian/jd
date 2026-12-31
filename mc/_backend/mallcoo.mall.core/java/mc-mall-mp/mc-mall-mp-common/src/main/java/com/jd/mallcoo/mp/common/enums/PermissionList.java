package com.jd.mallcoo.mp.common.enums;

/**
 * 权限列表常量
 * 对应.NET: Mc.Mall.MP.WebSite.Filters.PermissionList
 *
 * @author mallcoo
 */
public class PermissionList {
    
    /**
     * 地图设施配置权限
     */
    public static final String MapFacilityConfig = "MapFacilityConfig";
    
    /**
     * 管理员地图设施配置权限
     */
    public static final String AdminMapFacilityConfig = "AdminMapFacilityConfig";
    
    /**
     * 公告列表查看权限
     */
    public static final String NewsList = "NewsList";
    
    /**
     * 公告编辑权限
     */
    public static final String NewsEdit = "NewsEdit";

    /**
     * 反馈列表查看权限
     */
    public static final String MallQAList = "MallQAList";

    /**
     * 反馈编辑权限
     */
    public static final String MallQAEdit = "MallQAEdit";

    // 其他权限常量可以在这里添加

    private PermissionList() {
        // 私有构造函数，防止实例化
    }
}