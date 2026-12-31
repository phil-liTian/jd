package com.jd.mallcoo.mp.mp.contract.response.account;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入Excel响应
 * 对应 .NET AccountController.ImportExcel 返回数据
 */
@Data
@Schema(description = "导入Excel响应")
public class ImportExcelResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "保存的文件名")
    private String fileName;

    @Schema(description = "处理的记录数")
    private Integer recordCount;
}
