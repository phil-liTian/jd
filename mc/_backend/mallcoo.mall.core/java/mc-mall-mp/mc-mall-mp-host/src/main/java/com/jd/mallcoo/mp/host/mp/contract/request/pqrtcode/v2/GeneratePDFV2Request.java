package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 生成PDF任务V2请求
 * POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "生成PDF任务V2请求")
public class GeneratePDFV2Request {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "小票ID")
    private Long ticketId;

    @Schema(description = "投放点ID")
    private Long dpointId;

    @Schema(description = "下载类型")
    private Integer dltype;

    @Schema(description = "起始页索引")
    private Integer pageStartIndex = 0;

    @Schema(description = "结束页索引")
    private Integer pageEndIndex = 0;
}
