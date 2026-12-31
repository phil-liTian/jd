package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import lombok.Data;

import java.util.Map;

/**
 * Block视图模型
 */
@Data
public class BlockViewModel {
    
    private Map<String, String> styles;
    private Integer slideCount;
    private String directionClass;
    private String heightStyle;
    
    // TODO: 继承Entity.PageBuild.Block的属性
}
