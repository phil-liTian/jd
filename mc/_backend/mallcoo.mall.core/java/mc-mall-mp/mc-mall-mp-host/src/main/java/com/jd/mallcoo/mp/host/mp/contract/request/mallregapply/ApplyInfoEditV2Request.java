package com.jd.mallcoo.mp.host.mp.contract.request.mallregapply;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场申请编辑页面V2请求
 */
@Data
@Schema(description = "商场申请编辑页面V2请求")
public class ApplyInfoEditV2Request {

    @Schema(description = "申请ID")
    private Long id;
}
