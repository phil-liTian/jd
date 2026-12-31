package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存集团用户协议配置请求
 */
@Data
@Schema(description = "保存集团用户协议配置请求")
public class DoUserAgreementConfigSaveRequest {

    @Schema(description = "配置ID")
    private Long id;

    @Schema(description = "集团ID", required = true)
    private Long groupId;

    @Schema(description = "是否开启用户协议")
    private Boolean isOpenUserAgreement;
}
