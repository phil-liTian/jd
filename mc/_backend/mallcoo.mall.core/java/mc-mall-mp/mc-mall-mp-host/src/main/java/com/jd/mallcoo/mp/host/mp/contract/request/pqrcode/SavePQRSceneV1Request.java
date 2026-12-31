package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存PQR场景请求(V1版本)
 * 对应 C#: SavePQRScene参数
 */
@Data
@Schema(description = "保存PQR场景请求(V1)")
public class SavePQRSceneV1Request {

    @Schema(description = "场景数据JSON")
    private String postData;
}
