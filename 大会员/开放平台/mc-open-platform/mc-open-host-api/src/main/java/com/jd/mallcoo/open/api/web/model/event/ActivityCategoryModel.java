package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 活动分类模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ActivityCategoryModel {
    /**
     * 活动分类ID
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
