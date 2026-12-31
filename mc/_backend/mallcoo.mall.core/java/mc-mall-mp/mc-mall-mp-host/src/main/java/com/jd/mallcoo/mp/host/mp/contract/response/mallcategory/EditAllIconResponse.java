package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑全部业态图标响应DTO
 * 对应 .NET MallCategoryController.EditAllIcon 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑全部业态图标响应")
public class EditAllIconResponse {

    @Schema(description = "图标URL")
    private String iconUrl;

    @Schema(description = "全部业态对象")
    private MallCategory theAllCategory;

    @Schema(description = "错误信息")
    private String err;
}
