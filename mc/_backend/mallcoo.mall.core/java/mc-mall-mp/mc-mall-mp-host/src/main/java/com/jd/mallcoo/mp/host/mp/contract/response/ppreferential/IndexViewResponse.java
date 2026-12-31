package com.jd.mallcoo.mp.host.mp.contract.response.ppreferential;

import com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 首页配置数据响应
 */
@Data
@Schema(description = "首页配置数据响应")
public class IndexViewResponse {

    @Schema(description = "规则集参数模型")
    private RightsSetParamModel data;
}
