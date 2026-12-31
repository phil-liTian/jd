package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取集团用户协议配置请求
 */
@Data
@Schema(description = "获取集团用户协议配置请求")
public class GetGroupUserAgreementConfigRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;
}
