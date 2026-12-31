package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import lombok.Data;

/**
 * 内容视图模型
 */
@Data
public class ContentViewModel {
    
    private String photoSrc;
    private String timeRegion;
    private Integer width;
    private Integer height;
    private String divStyle;
    
    // TODO: 继承Entity.PageBuild.Content的属性
}
