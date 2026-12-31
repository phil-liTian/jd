package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场申请编辑页面V2响应
 */
@Data
@Schema(description = "商场申请编辑页面V2响应")
public class ApplyInfoEditV2Response {

    @Schema(description = "商场申请信息")
    private MallApply mallApply;

    @Schema(description = "集团列表")
    private List<MallGroup> groupList;

    @Schema(description = "省份列表")
    private List<BasicData> provinceList;

    @Schema(description = "项目分级列表")
    private List<BasicData> projectTypeList;

    @Schema(description = "项目能级列表")
    private List<BasicData> projectLevelList;

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "页面标题")
    private String title;
}
