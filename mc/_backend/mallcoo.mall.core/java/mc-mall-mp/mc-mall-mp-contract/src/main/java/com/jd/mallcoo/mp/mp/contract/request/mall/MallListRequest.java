package com.jd.mallcoo.mp.mp.contract.request.mall;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场列表查询请求DTO
 * 对应 .NET MallController.ListView 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场列表查询请求")
public class MallListRequest {

    @Schema(description = "城市")
    private String city;

    @Schema(description = "上线状态")
    private Integer online;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "商场类型")
    private Integer malltype;

    @Schema(description = "关键词")
    private String keywords;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
