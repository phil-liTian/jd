package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取活动优惠列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetEventListParam {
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
