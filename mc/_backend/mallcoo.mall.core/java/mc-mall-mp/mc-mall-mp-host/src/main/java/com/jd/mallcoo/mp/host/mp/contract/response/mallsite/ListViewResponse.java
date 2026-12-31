package com.jd.mallcoo.mp.host.mp.contract.response.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场站点列表数据响应
 * 对应 .NET MallSiteController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点列表数据响应")
public class ListViewResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码")
    private Integer pageIndex;

    @Schema(description = "页大小")
    private Integer pageSize;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "商场站点列表数据")
    private List<MallSiteItem> items;

    public static ListViewResponse success() {
        ListViewResponse response = new ListViewResponse();
        response.setViewName("ListView");
        return response;
    }

    /**
     * 商场站点列表项
     */
    @Data
    @Schema(description = "商场站点列表项")
    public static class MallSiteItem {

        @Schema(description = "站点ID")
        private Long id;

        @Schema(description = "商场ID")
        private Long mallID;

        @Schema(description = "站点名称")
        private String name;

        @Schema(description = "站点编码")
        private String code;

        @Schema(description = "站点状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;

        @Schema(description = "更新时间")
        private String updateTime;
    }
}
