package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改小票响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "修改小票响应")
public class TicketModifyPostResponse {

    @Schema(description = "是否成功")
    private Boolean success;
}
