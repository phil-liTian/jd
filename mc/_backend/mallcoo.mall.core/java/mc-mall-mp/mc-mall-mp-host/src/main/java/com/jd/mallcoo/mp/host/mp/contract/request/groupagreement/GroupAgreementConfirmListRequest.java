package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团协议确认列表请求
 */
@Data
@Schema(description = "集团协议确认列表请求")
public class GroupAgreementConfirmListRequest {

    @Schema(description = "集团ID", required = true)
    private Long mgroupId;
}
