package com.jd.mallcoo.mp.host.mp.contract.response.region;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionSyncConfigDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 区域同步配置响应
 * 对应 .NET RegionController.GetTengXunUrl 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区域同步配置响应")
public class RegionSyncConfigResponse {

    @JsonProperty("Data")
    @Schema(description = "同步配置数据")
    private RegionSyncConfigDto data;
}
