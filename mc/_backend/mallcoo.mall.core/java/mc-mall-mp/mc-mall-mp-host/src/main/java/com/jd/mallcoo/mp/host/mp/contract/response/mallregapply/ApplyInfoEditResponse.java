package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionCategory;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场申请编辑页面响应
 */
@Data
@Schema(description = "商场申请编辑页面响应")
public class ApplyInfoEditResponse {

    @Schema(description = "商场申请信息")
    private MallApply mallApply;

    @Schema(description = "集团列表")
    private List<MallGroup> groupList;

    @Schema(description = "省份列表")
    private List<Region> provinceList;

    @Schema(description = "项目分级列表")
    private List<BasicData> projectTypeList;

    @Schema(description = "项目能级列表")
    private List<BasicData> projectLevelList;

    @Schema(description = "产品列表")
    private List<PromotionCategory> productList;

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "页面标题")
    private String title;
}
