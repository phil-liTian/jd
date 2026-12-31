package com.jd.mallcoo.mp.mp.contract.response.promotion;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 活动分类模型
 *
 * @author mallcoo
 */
@Data
@Accessors(chain = true)
@Schema(description = "活动分类模型")
public class CategoryTypeModel {

    @JsonProperty("CategoryID")
    @Schema(description = "分类ID", example = "285")
    private Long CategoryID;

    @JsonProperty("CategoryName")
    @Schema(description = "分类名称", example = "亲子活动")
    private String CategoryName;

    @JsonProperty("TypeIcon")
    @Schema(description = "分类图标", example = "sp_mall/7d/da/ld/09-660a-4e19-bfc0-12ddf68e1921.png")
    private String TypeIcon;
}
