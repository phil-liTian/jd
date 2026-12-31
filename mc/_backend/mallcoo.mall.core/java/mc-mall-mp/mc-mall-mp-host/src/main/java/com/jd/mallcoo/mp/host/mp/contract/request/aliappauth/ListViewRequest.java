package com.jd.mallcoo.mp.host.mp.contract.request.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付宝应用授权列表数据请求
 * 对应 .NET AliAppAuthController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝应用授权列表数据请求")
public class ListViewRequest {

    @Schema(description = "关键词")
    private String keyword;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "ISV账号")
    private String isvAccount;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "ID")
    private Long ID;

    @Schema(description = "应用类型列表")
    private List<Integer> appTypes;

    @Schema(description = "排序字段")
    private String sf;

    @Schema(description = "排序方向")
    private String sd;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
