package com.jd.mallcoo.mp.host.mp.contract.response.mallgroup;

import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团商场列表页面响应
 * 对应 .NET MallGroupController.MallList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团商场列表页面响应")
public class MallListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long mgroupID;

    @Schema(description = "子集团ID")
    private Long subgroupID;

    @Schema(description = "商场列表")
    private List<MallDTO> mallList;

    @Schema(description = "城市列表")
    private List<String> cityList;

    public static MallListPageResponse success() {
        MallListPageResponse response = new MallListPageResponse();
        response.setViewName("MallList");
        return response;
    }
}
