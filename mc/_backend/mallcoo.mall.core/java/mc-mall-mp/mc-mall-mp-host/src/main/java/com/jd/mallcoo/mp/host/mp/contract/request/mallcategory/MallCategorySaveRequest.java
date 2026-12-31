package com.jd.mallcoo.mp.host.mp.contract.request.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/** 新增或编辑业态的结构化参数。 */
@Data
@Schema(description = "保存业态参数")
public class MallCategorySaveRequest {
    @Schema(description = "业态ID；新增时不传")
    private Long id;
    @Schema(description = "商场ID")
    private Long mallId;
    @Schema(description = "父业态代码；一级业态传0")
    private Integer parentCode;
    @Schema(description = "业态名称")
    private String name;
    @Schema(description = "排序权重")
    private Integer order;
    @Schema(description = "颜色")
    private String color;
    @Schema(description = "图标地址")
    private String icon;
    @Schema(description = "业态类型")
    private Integer categoryType;
}
