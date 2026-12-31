package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入导出页面响应DTO
 * 对应 Excel, ExcelUpdate, ImportLogo, ImportPhoto
 *
 * @author mallcoo
 */
@Data
@Schema(description = "导入导出页面响应")
public class ImportExportPageResponse {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "用户ID")
    private Long userId;

    @Schema(description = "选中菜单")
    private String selMenu;
}
