package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场申请列表数据响应
 */
@Data
@Schema(description = "商场申请列表数据响应")
public class ListViewResponse {

    @Schema(description = "商场申请列表")
    private List<MallApply> mallApplyList;

    @Schema(description = "分页器HTML")
    private String pager;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "视图名称")
    private String viewName;
}
