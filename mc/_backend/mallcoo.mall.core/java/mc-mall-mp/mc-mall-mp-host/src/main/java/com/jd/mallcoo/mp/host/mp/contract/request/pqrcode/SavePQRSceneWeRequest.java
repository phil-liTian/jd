package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import com.jd.mallcoo.mp.pojo.entity.pqr.PQRTemplateMessage;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 保存PQR场景请求(We版本)
 * 对应 C#: SavePQRSceneWe参数
 */
@Data
@Schema(description = "保存PQR场景请求(We版本)")
public class SavePQRSceneWeRequest {

    @Schema(description = "场景数据JSON")
    private String postData;

    @Schema(description = "投放点列表")
    private List<PQRLocation> locationData;

    @Schema(description = "模板消息")
    private PQRTemplateMessage templateMessage;

    @Schema(description = "系统功能数据JSON")
    private String sysfunctionData;

    @Schema(description = "第三方AppID")
    private String thirdAppID;
}
