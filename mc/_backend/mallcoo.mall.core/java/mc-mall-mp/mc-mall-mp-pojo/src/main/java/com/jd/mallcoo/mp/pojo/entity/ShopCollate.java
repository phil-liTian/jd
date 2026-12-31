package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户排序配置
 */
@Data
public class ShopCollate {

    /**
     * 是否选中
     */
    @Field("IsChecked")
    @JsonProperty("IsChecked")
    private Boolean isChecked;

    /**
     * 对应 Enum.ShopSort 的排序类型
     */
    @Field("ShopSort")
    @JsonProperty("ShopSort")
    private Integer shopSort;

    /**
     * 排序名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;
}
