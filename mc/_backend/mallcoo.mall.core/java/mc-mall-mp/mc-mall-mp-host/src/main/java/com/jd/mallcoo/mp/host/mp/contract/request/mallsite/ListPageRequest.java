package com.jd.mallcoo.mp.host.mp.contract.request.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场站点列表页面请求
 * 对应 .NET MallSiteController.List 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点列表页面请求")
public class ListPageRequest {

    @Schema(description = "商场ID")
    private Long mallID;
}
