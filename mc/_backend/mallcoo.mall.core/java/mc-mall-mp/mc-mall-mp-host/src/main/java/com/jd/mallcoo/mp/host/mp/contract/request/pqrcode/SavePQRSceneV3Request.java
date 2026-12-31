package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 保存PQR场景请求(V3版本)
 * 对应 C#: SavePQRSceneV3参数
 */
@Data
@Schema(description = "保存PQR场景请求(V3)")
public class SavePQRSceneV3Request {

    @Schema(description = "场景数据")
    private String postData;

    @Schema(description = "投放点数列表")
    private List<PQRLocation> locationData;

    @Schema(description = "系统功能数据JSON字符串")
    private String sysfunctionData;

    @Schema(description = "第三方小程序AppID")
    private String thirdAppID;
}