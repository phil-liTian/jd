package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图标列表视图请求
 */
@Data
@Schema(description = "图标列表视图请求")
public class IconListViewRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;
}
