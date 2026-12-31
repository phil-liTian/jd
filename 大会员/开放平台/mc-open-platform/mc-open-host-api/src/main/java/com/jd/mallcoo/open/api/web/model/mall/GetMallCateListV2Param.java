package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotNull;

/**
 * 获取业态列表V2参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMallCateListV2Param {
    /**
     * 业态层级
     */
    @NotNull(message = "业态层级不能为空")
    @JsonProperty("Level")
    private Integer level;

    /**
     * 父级ID
     */
    @JsonProperty("ParentID")
    private Long parentID;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    private Integer pageSize;
}
