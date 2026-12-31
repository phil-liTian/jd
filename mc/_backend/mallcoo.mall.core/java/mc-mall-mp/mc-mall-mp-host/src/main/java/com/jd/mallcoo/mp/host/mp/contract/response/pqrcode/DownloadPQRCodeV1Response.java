package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 下载二维码V1响应
 * 对应 C#: DownLoadPQRCode返回
 */
@Data
@Schema(description = "下载二维码V1响应")
public class DownloadPQRCodeV1Response {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "文件路径")
    private String filePath;

    @Schema(description = "文件名")
    private String fileName;

    @Schema(description = "错误消息")
    private String errorMessage;
}
