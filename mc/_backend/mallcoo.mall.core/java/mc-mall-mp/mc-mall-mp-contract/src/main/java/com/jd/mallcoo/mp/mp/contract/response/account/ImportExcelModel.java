package com.jd.mallcoo.mp.mp.contract.response.account;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "导入Excel响应")
public class ImportExcelModel {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;
}
