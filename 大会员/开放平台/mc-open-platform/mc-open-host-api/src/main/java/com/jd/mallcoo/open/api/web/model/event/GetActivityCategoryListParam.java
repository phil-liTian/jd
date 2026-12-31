package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotNull;

/**
 * 获取活动分类列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetActivityCategoryListParam {
    /**
     * 父级分类ID
     */
    @JsonProperty("ParentID")
    private Long parentID;
}
