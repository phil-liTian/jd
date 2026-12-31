package com.jd.mallcoo.mp.host.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检查行数据响应
 * 对应 .NET ShopController.CheckRow 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "检查行数据响应")
public class CheckRowResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "是否有效")
    private Boolean valid;

    @Schema(description = "错误字段列表")
    private String errorFields;
}
