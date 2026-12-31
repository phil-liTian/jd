package com.jd.mallcoo.open.api.web.model.bi;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * Bookmark 基础模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BaseBookmarkModel {
    /**
     * 书签数据，可以是各种类型的分析结果
     */
    private Object data;
}
