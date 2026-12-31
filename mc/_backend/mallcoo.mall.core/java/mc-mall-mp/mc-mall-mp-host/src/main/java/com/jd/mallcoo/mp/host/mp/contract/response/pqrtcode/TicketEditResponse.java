package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 小票编辑页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "小票编辑页面响应")
public class TicketEditResponse {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "小程序列表")
    private List<WxMiniAppModel> weAppData;
}
