package com.jd.mallcoo.mp.host.mp.contract.response.mallgroup;

import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallGroupDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团列表数据响应
 * 对应 .NET MallGroupController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团列表数据响应")
public class ListViewResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团列表")
    private List<MallGroupDTO> groupList;

    @Schema(description = "分页器HTML")
    private String pager;

    @Schema(description = "集团ID")
    private Long groupId;

    @Schema(description = "总记录数")
    private Long totalCount;

    public static ListViewResponse success() {
        ListViewResponse response = new ListViewResponse();
        response.setViewName("ListView");
        return response;
    }
}
