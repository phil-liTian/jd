package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团协议确认列表响应
 */
@Data
@Schema(description = "集团协议确认列表响应")
public class GroupAgreementConfirmListResponse {

    @Schema(description = "集团ID")
    private Long groupId;
}
