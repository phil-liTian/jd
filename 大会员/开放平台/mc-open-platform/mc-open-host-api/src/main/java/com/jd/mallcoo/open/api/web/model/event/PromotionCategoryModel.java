package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 优惠分类模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PromotionCategoryModel {
    /**
     * 活动分类ID (注意:C#代码中使用的是ActivityCategoryID字段名)
     */
    private Long activityCategoryID;

    /**
     * 分类名称
     */
    private String name;

    /**
     * 类型图标
     */
    private String typeIcon;
}
