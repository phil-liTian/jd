package com.jd.mallcoo.mp.host.mp.contract.response.mallgroup;

import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团商场列表数据响应
 * 对应 .NET MallGroupController.MallListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团商场列表数据响应")
public class MallListViewResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "商场列表")
    private List<MallDTO> mallList;

    @Schema(description = "分页器HTML")
    private String pager;

    @Schema(description = "集团ID")
    private Long mgroupID;

    @Schema(description = "子集团ID")
    private Long subgroupId;

    @Schema(description = "商场ID")
    private Long mid;

    @Schema(description = "城市")
    private String city;

    @Schema(description = "上线状态")
    private Integer online;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "商场类型")
    private Integer malltype;

    @Schema(description = "总记录数")
    private Long totalCount;

    /**
     * 设置商场列表（兼容方法，实际设置mallList）
     * @param list 商场列表
     */
    public void setList(List<MallDTO> list) {
        this.mallList = list;
    }

    public static MallListViewResponse success() {
        MallListViewResponse response = new MallListViewResponse();
        response.setViewName("MallListView");
        return response;
    }
}
