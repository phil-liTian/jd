package com.jd.mallcoo.mp.mp.contract.request.ics;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 智能客服账号编辑请求DTO
 * 对应 .NET IcsController.AccountEdit 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "智能客服账号编辑请求")
public class AccountEditRequest {

    @Schema(description = "账号ID", example = "1")
    private Long id;
}
