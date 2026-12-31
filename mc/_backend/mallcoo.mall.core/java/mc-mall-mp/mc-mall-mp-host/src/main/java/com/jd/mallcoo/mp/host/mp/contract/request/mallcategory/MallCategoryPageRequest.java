package com.jd.mallcoo.mp.host.mp.contract.request.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/** 业态分页查询参数。 */
@Data
@Schema(description = "业态分页查询参数")
public class MallCategoryPageRequest {
    @Schema(description = "商场ID")
    private Long mallId;
    @Schema(description = "业态名称")
    private String name;
    @Schema(description = "父业态代码")
    private Integer parentCode;
    @Schema(description = "业态级别")
    private Integer level;
    @Schema(description = "状态")
    private Integer status;
    @Schema(description = "页码")
    private Integer pageIndex = 1;
    @Schema(description = "每页条数")
    private Integer pageSize = 10;
}
