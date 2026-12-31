package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import lombok.Data;

import java.util.List;

/**
 * 行视图模型
 */
@Data
public class RowViewModel {
    
    private Boolean isFull;
    private Boolean inMP;
    private String textFloatClass;
    private String classEx;
    private String wholeStyle;
    
    /**
     * 标题block列表
     */
    private List<Object> titleBlocks;
    private List<Object> dyBlocks;
    private List<Object> vDyBlocks;
    private List<Object> vDyTitleBlocks;
    
    // TODO: 继承Entity.PageBuild.Row的属性
}
