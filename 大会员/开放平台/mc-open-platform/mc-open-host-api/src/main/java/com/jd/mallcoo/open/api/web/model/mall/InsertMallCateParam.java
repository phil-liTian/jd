package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotBlank;

/**
 * 新增商场业态参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class InsertMallCateParam {
    /**
     * 业态名称
     */
    @NotBlank(message = "业态名称不能为空")
    @JsonProperty("Name")
    private String name;

    /**
     * 业态编码
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 排序
     */
    @JsonProperty("Sort")
    private Integer sort;

    /**
     * 图标
     */
    @JsonProperty("Icon")
    private String icon;

    /**
     * 父级ID
     */
    @JsonProperty("ParentID")
    private Long parentID;

    /**
     * 排序
     */
    @JsonProperty("Order")
    private Integer order;

    /**
     * 业态类型
     */
    @JsonProperty("CategoryType")
    private Integer categoryType;
}
