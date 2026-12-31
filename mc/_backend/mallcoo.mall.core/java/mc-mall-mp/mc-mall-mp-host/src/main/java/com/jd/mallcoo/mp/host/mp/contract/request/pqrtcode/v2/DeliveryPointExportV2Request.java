package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导出投放点信息V2请求
 * POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "导出投放点信息V2请求")
public class DeliveryPointExportV2Request {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "小票ID")
    private Integer ticketId;
}
