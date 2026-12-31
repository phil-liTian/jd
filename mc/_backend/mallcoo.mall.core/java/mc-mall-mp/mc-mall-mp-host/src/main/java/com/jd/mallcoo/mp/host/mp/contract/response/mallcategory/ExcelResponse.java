package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入业态响应DTO
 * 对应 .NET MallCategoryController.Excel 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "导入业态响应")
public class ExcelResponse {

    @Schema(description = "视图名称")
    @JsonProperty("MallID")
    private Long mallId;

    @JsonProperty("UserID")
    private Long userId;
}
