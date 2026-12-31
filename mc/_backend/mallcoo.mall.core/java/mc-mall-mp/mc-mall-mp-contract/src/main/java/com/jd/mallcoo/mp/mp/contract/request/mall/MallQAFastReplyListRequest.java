package com.jd.mallcoo.mp.mp.contract.request.mall;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 快捷回复列表查询请求DTO
 * 对应 .NET MallController.MallQAFastReplyListView 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "快捷回复列表查询请求")
public class MallQAFastReplyListRequest {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
