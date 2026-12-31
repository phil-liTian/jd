package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 导入投放点V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "导入投放点V2响应")
public class ExcelImportV2Response {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String message;

    @Schema(description = "导入数据列表")
    private List<DeliveryImportItem> data;

    @Schema(description = "具体错误明细，每行一条")
    private List<String> errors;
}

