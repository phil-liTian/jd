package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 生成二维码V2请求
 * POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "生成二维码V2请求")
public class GeneratePQRCodeV2Request {

    @Schema(description = "小票ID")
    private Long ticketId;

    @Schema(description = "投放点ID")
    private Long pointId;

    @Schema(description = "投放ID")
    private Long putId;

    @Schema(description = "结束时间")
    private LocalDateTime endTime;
}
