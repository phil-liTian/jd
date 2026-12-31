package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团用户协议编辑请求
 */
@Data
@Schema(description = "集团用户协议编辑请求")
public class GroupUserAgreementEditRequest {

    @Schema(description = "协议ID")
    private Long id;

    @Schema(description = "集团ID", required = true)
    private Long mgroupId;

    @Schema(description = "是否复制")
    private Boolean isCopy = false;
}
