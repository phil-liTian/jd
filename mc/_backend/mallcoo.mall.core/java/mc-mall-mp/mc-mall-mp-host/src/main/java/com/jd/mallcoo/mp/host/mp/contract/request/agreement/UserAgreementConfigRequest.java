package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户协议管理请求
 */
@Data
@Schema(description = "用户协议管理请求")
public class UserAgreementConfigRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallId;
}
