package com.jd.mallcoo.mp.host.mp.contract.response.mallgroup;

import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallGroupDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团列表页面响应
 * 对应 .NET MallGroupController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团列表页面响应")
public class ListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long groupId;

    private List<MallGroupDTO> groupSearch;

    public static ListPageResponse success() {
        ListPageResponse response = new ListPageResponse();
        response.setViewName("List");
        return response;
    }
}
