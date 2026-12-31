package com.jd.mallcoo.mp.host.mp.contract.request.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/** “全部”业态图标的保存参数。 */
@Data
@Schema(description = "保存全部业态图标参数")
public class MallCategoryIconRequest {
    @Schema(description = "商场ID")
    private Long mallId;
    @Schema(description = "图标地址")
    private String icon;
}
