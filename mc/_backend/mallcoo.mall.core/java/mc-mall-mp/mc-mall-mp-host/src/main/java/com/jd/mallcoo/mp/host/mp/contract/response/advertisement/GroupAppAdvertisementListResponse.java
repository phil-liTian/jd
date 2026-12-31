package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团APP广告列表响应
 */
@Data
@Schema(description = "集团APP广告列表响应")
public class GroupAppAdvertisementListResponse {

    @Schema(description = "是否有权限")
    private Boolean hasPermission;
}
