package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementConfigDTO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团用户协议管理响应
 */
@Data
@Schema(description = "集团用户协议管理响应")
public class GroupUserAgreementConfigResponse {

    @Schema(description = "当前用户协议")
    private GroupUserAgreementDTO curUserAgreement;

    @Schema(description = "用户协议配置")
    private GroupUserAgreementConfigDTO userAgreementConfig;

    @Schema(description = "集团ID")
    private Long groupId;
}
