package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import com.jd.mallcoo.mp.mp.contract.response.shop.MallCategoryDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 业态编辑响应DTO
 * 对应 .NET MallCategoryController.Edit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态编辑响应")
public class MallCategoryEditResponse {

    @Schema(description = "业态信息")
    private MallCategoryDto mallCategory;

    @Schema(description = "父业态列表")
    private java.util.List<MallCategoryDto> parentMallCategoryList;
}
