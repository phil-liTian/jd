package com.jd.mallcoo.mp.host.mp.contract.request.mallregapply;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 审核信息编辑页面V2请求
 */
@Data
@Schema(description = "审核信息编辑页面V2请求")
public class AuditInfoEditV2Request {

    @Schema(description = "申请ID")
    private Long id;
}
