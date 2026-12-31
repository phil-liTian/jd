package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 协议确认列表请求
 */
@Data
@Schema(description = "协议确认列表请求")
public class AgreementConfirmListRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallId;
}
