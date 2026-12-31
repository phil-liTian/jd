package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 二级业态列表响应DTO
 * 对应 .NET MallCategoryController.GetSubCategoryList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "二级业态列表响应")
public class SubCategoryListResponse {

    @Schema(description = "子业态列表")
    private List<MallCategory> subCategoryList;

    @Schema(description = "错误信息")
    private String err;
}
