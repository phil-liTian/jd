package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

@Data
public class MenuPermissionTreeDTO {

    private String appId;
    private String appName;
    private List<MenuDTO> menuList;

    @Data
    public static class MenuDTO {
        private String menuId;
        private String menuName;
        private String parentId;
        private List<PermissionPoint> relatedPermissionIdList;
        private List<MenuDTO> menuList;
    }

    @Data
    public static class PermissionPoint {
        private Long permissionId;
        private String permissionName;
        private Integer isGroup;
        private Integer siteId;
        private String menuPath;
        private List<PermissionPoint> relatedPermissionIdList;
    }
}
