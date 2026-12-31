package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.TemplateContentDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存模板设置V2请求
 * POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "保存模板设置V2请求")
public class PostSetTempV2Request {

    @Schema(description = "小票ID")
    private Long id;

    @Schema(description = "模板内容（小驼峰命名）")
    private TemplateContentDTOV2 templateContent;
}
