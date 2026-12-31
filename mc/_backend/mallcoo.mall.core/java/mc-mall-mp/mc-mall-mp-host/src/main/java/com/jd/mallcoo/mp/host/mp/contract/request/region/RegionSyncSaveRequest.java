package com.jd.mallcoo.mp.host.mp.contract.request.region;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存区域同步配置请求
 */
@Data
@Schema(description = "保存区域同步配置请求")
public class RegionSyncSaveRequest {

    @Schema(description = "腾讯地址URL")
    private String regionUrl;
}
