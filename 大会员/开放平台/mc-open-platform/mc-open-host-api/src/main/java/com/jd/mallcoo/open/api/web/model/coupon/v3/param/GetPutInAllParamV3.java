package com.jd.mallcoo.open.api.web.model.coupon.v3.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 获取券投放数据接口入参【V3】
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPutInAllParamV3 {

    /**
     * 投放ID集合
     */
    @JsonProperty("PicmIDList")
    private List<String> picmIDList;

    /**
     * 每页展示条数
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 20;

    /**
     * 当前页数
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;
}
