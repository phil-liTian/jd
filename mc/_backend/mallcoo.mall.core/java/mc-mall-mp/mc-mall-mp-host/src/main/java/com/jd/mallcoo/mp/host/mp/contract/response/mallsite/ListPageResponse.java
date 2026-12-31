package com.jd.mallcoo.mp.host.mp.contract.response.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场站点列表页面响应
 * 对应 .NET MallSiteController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点列表页面响应")
public class ListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "商场ID")
    private Long mallID;

    public static ListPageResponse success() {
        ListPageResponse response = new ListPageResponse();
        response.setViewName("List");
        return response;
    }
}
