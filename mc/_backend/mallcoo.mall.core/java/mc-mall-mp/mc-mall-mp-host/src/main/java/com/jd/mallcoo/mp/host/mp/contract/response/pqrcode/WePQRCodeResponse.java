package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 小程序二维码响应
 * 对应 C#: GetWePQRCode返回
 */
@Data
@Schema(description = "小程序二维码响应")
public class WePQRCodeResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "Base64图片数据")
    private String base64String;

    @Schema(description = "文件名")
    private String fileName;
}
