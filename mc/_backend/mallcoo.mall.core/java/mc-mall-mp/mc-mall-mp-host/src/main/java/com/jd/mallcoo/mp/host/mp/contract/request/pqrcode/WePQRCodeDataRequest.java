package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取小程序二维码请求
 * 对应 C#: WePQRCodeData
 */
@Data
@Schema(description = "获取小程序二维码请求")
public class WePQRCodeDataRequest {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "小程序AppID")
    private String appID;

    @Schema(description = "系统功能数据JSON")
    private String sysfunctionData;

    @Schema(description = "二维码宽度")
    private Long width;
}
