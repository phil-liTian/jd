package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeDTO;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeInfoDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 下载二维码页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "下载二维码页面响应")
public class DownLoadViewResponse {

    @Schema(description = "小票二维码")
    @JsonProperty("TicketEntity")
    private SmallTicketQrCodeDTO ticketEntity;

    @Schema(description = "是否需要设置模板")
    @JsonProperty("NeedTemplate")
    private Boolean needTemplate;

    @Schema(description = "消息")
    @JsonProperty("Message")
    private String message;

    @Schema(description = "小票二维码信息列表")
    @JsonProperty("TicketInfoList")
    private List<SmallTicketQrCodeInfoDTO> ticketInfoList;
}
