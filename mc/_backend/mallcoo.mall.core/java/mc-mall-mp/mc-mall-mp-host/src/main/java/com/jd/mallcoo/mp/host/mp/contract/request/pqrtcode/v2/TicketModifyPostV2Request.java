package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改小票数据V2请求
 * POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "修改小票数据V2请求")
public class TicketModifyPostV2Request {

    @Schema(description = "小票数据（小驼峰命名）")
    private SmallTicketQrCodeDTOV2 ticket;
}
