package com.jd.mallcoo.open.api.web.model.bi;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商场标签模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MallTagModel {
    private Long projectId;
    private String projectName;
    private Integer projectType;
    private Object defaultTags;
    private Object customTags;
    private Object thirdPartyTags;
}
