package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * PQR场景编辑V2响应
 * 对应 C#: PQRSceneEditV2返回
 */
@Data
@Schema(description = "PQR场景编辑V2响应")
public class PQRSceneEditV2Response {

    @Schema(description = "场景信息")
    @JsonProperty("Scene")
    private PQRSceneDTO scene;

    @Schema(description = "投放点列表")
    @JsonProperty("Locations")
    private List<PQRLocationDto> locations;

    @Schema(description = "业务类型")
    @JsonProperty("BusinessType")
    private Integer businessType;
}
