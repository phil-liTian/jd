package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 投放点列表视图V2请求
 */
@Data
@Schema(description = "投放点列表视图V2请求")
public class PQRLocationListViewV2Request {

    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @Schema(description = "场景ID", required = true)
    private String sceneId;

    @Schema(description = "投放点名称筛选，可为空")
    private String location;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;
}
