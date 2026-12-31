package com.jd.mallcoo.mp.mp.contract.response.mall;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 权限检查响应DTO
 * 对应 .NET MallController.IsHasPermission 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "权限检查响应")
public class PermissionCheckResponse {

    @Schema(description = "是否有权限")
    private Boolean isHasPermission;
}
