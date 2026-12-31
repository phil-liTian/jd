package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 场景列表视图V2请求
 */
@Data
@Schema(description = "场景列表视图V2请求")
public class PQRSceneListViewV2Request {

    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;

    @Schema(description = "搜索关键字，可为空，用于模糊匹配场景名称")
    private String keyword;

    @Schema(description = "业务类型筛选，可为空")
    private Integer businessType;
}
