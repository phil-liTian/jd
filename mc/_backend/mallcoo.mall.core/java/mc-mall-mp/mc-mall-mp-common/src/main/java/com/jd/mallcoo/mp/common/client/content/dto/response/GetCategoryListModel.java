package com.jd.mallcoo.mp.common.client.content.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 分类列表模型
 * 对应 C#: GetCategoryListModel
 */
@Data
@Accessors(chain = true)
public class GetCategoryListModel {
    
    /** 分类列表 */
    private List<ContentCategoryModel> list;
    
    /** 父分类名称 */
    private String pname;
    
    /**
     * 内容分类模型
     */
    @Data
    @Accessors(chain = true)
    public static class ContentCategoryModel {
        
        /** 分类ID */
        private Long id;
        
        /** 分类名称 */
        private String name;
        
        /** 父分类ID */
        private Long pid;
        
        /** 排序 */
        private Integer sort;
    }
}