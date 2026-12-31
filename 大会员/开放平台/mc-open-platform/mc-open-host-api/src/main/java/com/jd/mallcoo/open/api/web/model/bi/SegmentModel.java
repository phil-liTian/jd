package com.jd.mallcoo.open.api.web.model.bi;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 分组模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SegmentModel {
    private String name;
    private Integer executeCount;
}
