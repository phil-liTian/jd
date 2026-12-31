package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 重设模板页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "重设模板页面响应")
public class ModifyTempContentResponse {

    @Schema(description = "小票二维码")
    @JsonProperty("TicketEntity")
    private SmallTicketQrCodeDTO ticketEntity;
}
