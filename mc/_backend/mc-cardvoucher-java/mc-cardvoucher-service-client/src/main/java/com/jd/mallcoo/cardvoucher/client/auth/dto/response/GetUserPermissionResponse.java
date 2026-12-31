package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 获取用户权限响应
 */
@Data
@Accessors(chain = true)
public class GetUserPermissionResponse {
    private List<PermissionItem> permissions;
    
    @Data
    @Accessors(chain = true)
    public static class PermissionItem {
        private String permissionCode;
        private String permissionName;
    }
}