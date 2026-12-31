package com.jd.mallcoo.mp.common.client.shopping.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class CategoryCustomerModel {

    @JsonProperty("ID")
    private Long id;

    /// <summary>聚合分类名称</summary>
    @JsonProperty("Name")
    private String name;
}
