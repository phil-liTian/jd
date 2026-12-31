package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存用户协议配置请求
 */
@Data
@Schema(description = "保存用户协议配置请求")
public class DoUserAgreementConfigSaveRequest {

    @Schema(description = "配置ID（为空或0表示新增）")
    private Long id;

    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @Schema(description = "是否开启用户协议")
    private Boolean isOpenUserAgreement;

    @Schema(description = "是否使用集团用户协议")
    private Boolean isUseGroupUserAgreement;
}
