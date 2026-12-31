package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 隐私协议授权列表请求
 */
@Data
@Schema(description = "隐私协议授权列表请求")
public class PrivacyAgreementAuthListRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallId;
}
