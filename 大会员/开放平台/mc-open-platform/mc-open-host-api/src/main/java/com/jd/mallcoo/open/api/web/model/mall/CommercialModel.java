package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 业态模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CommercialModel {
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
     * 状态
     */
    private Integer status;

    /**
     * 类型/层级
     */
    private Integer type;
}
