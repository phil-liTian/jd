package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商场业态V2模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MallCategoryV2Model {
    /**
     * ID
     */
    private Long id;

    /**
     * 业态名称
     */
    private String name;

    /**
     * 业态编码
     */
    private String code;

    /**
     * 排序
     */
    private Integer sort;

    /**
     * 图标
     */
    private String icon;

    /**
     * 父级ID
     */
    private Long parentID;

    /**
     * 父级名称
     */
    private String parentName;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 排序
     */
    private Integer order;

    /**
     * 业态类型
     */
    private Integer categoryType;
}
