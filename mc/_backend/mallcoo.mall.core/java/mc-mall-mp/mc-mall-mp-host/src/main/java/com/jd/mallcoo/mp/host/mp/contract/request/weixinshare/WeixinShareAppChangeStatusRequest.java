package com.jd.mallcoo.mp.host.mp.contract.request.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享应用修改状态请求
 */
@Data
@Schema(description = "微信分享应用修改状态请求")
public class WeixinShareAppChangeStatusRequest {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "应用商场ID")
    private Long appMallID;

    @Schema(description = "状态")
    private Integer status;
}
