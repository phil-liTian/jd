package com.jd.mallcoo.mp.host.mp.contract.request.region;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑区域请求
 * 对应 .NET RegionController.RegionEdit 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑区域请求")
public class RegionEditRequest {

    @Schema(description = "区域ID")
    private Long regionId;
}
